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

    Public Class ImageCopyUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_gameFeatureFactory As GameFeatureFactory
        Public f_features As Features
        Public f_openGLFeatureFactory As OpenGLFeatureFactory
        Public f_openGLUtil As OpenGLUtil
        Public f_openGLESImageExclusionUtil As OpenGLESImageExclusionUtil
        Public f_NO_COPY As String
        Public f_UNABLE As String
        Public f_INFORMATION As String
        Public f_LEADERBOARD As String
        Public Shared f_instance As ImageCopyUtil

        Shared Sub New()
            ImageCopyUtil.f_instance = New ImageCopyUtil()
        End Sub

        Private Sub jfields_ImageCopyUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_gameFeatureFactory = GameFeatureFactory.getInstance()
            Me.f_features = Features.getInstance()
            Me.f_openGLFeatureFactory = OpenGLFeatureFactory.getInstance()
            Me.f_openGLUtil = OpenGLUtil.getInstance()
            Me.f_openGLESImageExclusionUtil = OpenGLESImageExclusionUtil.getInstance()
            Me.f_NO_COPY = "SWT should not copy images after initial loading as the alpha is not honored"
            Me.f_UNABLE = "Unable to scale image without dimensions"
            Me.f_INFORMATION = "about_"
            Me.f_LEADERBOARD = "leaderboard"
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageCopyUtil
        Return ImageCopyUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageCopyUtil()
        End Sub
    

        Public Overridable Overloads Function createImageForRotation(ByVal originalImage As Image) As Image
        If Me.f_features.isFeature(Me.f_openGLFeatureFactory.f_OPENGL) Then
            Dim image_ As Image = originalImage
            image_ = SwtOpenGLESImageBridge.addImage(Me.f_openGLUtil, image_)
            Return image_
        Else
            Return Me.createImage(originalImage)
        End If
        End Function
    

        Public Overridable Overloads Function createImage(ByVal originalImage As Image) As Image
        If Not (Me.f_features.isFeature(Me.f_gameFeatureFactory.f_POST_IMAGE_LOADING_MODIFICATION)) Then
            Me.f_logUtil.putF(Me.f_NO_COPY, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Return originalImage
        End If
        Dim originalImage2 As Image = originalImage
        If Me.f_features.isFeature(Me.f_openGLFeatureFactory.f_OPENGL) Then
            If originalImage.[getType]() >= OpenGLESImage.f_TYPE Then
                Dim openGLESImage_ As OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(originalImage)
                originalImage2 = SwtOpenGLESImageBridge.getBitmapImage(openGLESImage_)
            End If
        End If
        Dim image_ As Image = Nothing
        If originalImage2.isMutable() Then
            Dim originalMutableImage As SwtMutableImage = CType(originalImage2, SwtMutableImage)
            image_ = New SwtMutableImage(SwtDeviceComponent.createImage(originalMutableImage.f_image.getImageData()))
        Else
            Dim originalImmutableImage As SwtImmutableImage = CType(originalImage2, SwtImmutableImage)
            image_ = New SwtMutableImage(SwtDeviceComponent.createImage(originalImmutableImage.f_image.getImageData()))
        End If
        image_ = SwtOpenGLESImageBridge.addImage(Me.f_openGLUtil, image_)
        Return image_
        End Function
    

        Public Overridable Overloads Function createImageWH(ByVal originalImage As Image, ByVal width As Integer, ByVal height As Integer, ByVal mutable As Boolean) As Image
        Dim originalImage2 As Image = originalImage
        If Not (Me.f_features.isFeature(Me.f_gameFeatureFactory.f_POST_IMAGE_LOADING_MODIFICATION)) Then
            Me.f_logUtil.putF(Me.f_NO_COPY, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Return originalImage
        End If
        If Me.f_features.isFeature(Me.f_openGLFeatureFactory.f_OPENGL) Then
            If SwtOpenGLESImageBridge.isCustomScaling(Me.f_openGLESImageExclusionUtil, originalImage) Then
                Return Me.createImage2(originalImage, width, height, mutable)
            End If
            If originalImage.[getType]() >= OpenGLESImage.f_TYPE Then
                Dim openGLESImage_ As OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(originalImage)
                originalImage2 = SwtOpenGLESImageBridge.getBitmapImage(openGLESImage_)
            End If
        End If
        Dim image_ As Image = Nothing
        If originalImage2.isMutable() AndAlso mutable Then
            Dim originalMutableImage As SwtMutableImage = CType(originalImage2, SwtMutableImage)
            If originalMutableImage.getImage() IsNot Nothing Then
                Dim imageData2 As ImageData = originalMutableImage.f_image.getImageData()
                Dim imageData_ As ImageData = imageData2.scaledTo(width, height)
                image_ = New SwtMutableImage(SwtDeviceComponent.createImage(imageData_))
            Else
                image_ = New SwtMutableImage(originalMutableImage.getName(), New PostLoadSwtMutableImageProcessor(originalMutableImage))
            End If
        Else
            Dim originalImmutableImage As SwtImmutableImage = CType(originalImage2, SwtImmutableImage)
            If originalImmutableImage.getImage() IsNot Nothing Then
                Dim imageData2 As ImageData = originalImmutableImage.f_image.getImageData()
                If (width > 0) AndAlso (height > 0) Then
                    Dim imageData_ As ImageData = imageData2.scaledTo(width, height)
                    image_ = New SwtImmutableImage(originalImage.getName(), SwtDeviceComponent.createImage(imageData_))
                Else
                    Me.f_logUtil.putF(Me.f_UNABLE, Me, Me.f_commonStrings.f_CONSTRUCTOR)
                    image_ = New SwtImmutableImage(originalImmutableImage.getName(), New PostLoadSwtImmutableImageProcessor(originalImmutableImage))
                End If
            Else
                image_ = New SwtImmutableImage(originalImmutableImage.getName(), New PostLoadSwtImmutableImageProcessor(originalImmutableImage))
            End If
        End If
        image_ = SwtOpenGLESImageBridge.addImage(Me.f_openGLUtil, image_)
        Return image_
        End Function
    

        Public Overridable Overloads Function createImage2(ByVal originalImage As Image, ByVal width As Integer, ByVal height As Integer, ByVal mutable As Boolean) As Image
        Dim originalImage2 As Image = originalImage
        If Not (Me.f_features.isFeature(Me.f_gameFeatureFactory.f_POST_IMAGE_LOADING_MODIFICATION)) Then
            Me.f_logUtil.putF(Me.f_NO_COPY, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Return originalImage
        End If
        Dim image_ As Image = Nothing
        If Me.f_features.isFeature(Me.f_openGLFeatureFactory.f_OPENGL) Then
            Dim displayInfoSingleton_ As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
            If originalImage.[getType]() >= OpenGLESImage.f_TYPE Then
                Dim openGLESImage_ As OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(originalImage)
                Dim openGLESImageProperties_ As OpenGLESImageProperties = openGLESImage_.f_openGLESImageProperties
                Dim openGLWidth As Integer = openGLESImage_.f_openGLBitmap.getWidth()
                Dim openGLHeight As Integer = openGLESImage_.f_openGLBitmap.getHeight()
                openGLESImageProperties_.f_scaleX2 = ((CSng(width)) / openGLWidth)
                openGLESImageProperties_.f_scaleX = openGLESImageProperties_.f_scaleX2
                openGLESImageProperties_.f_scaleY2 = ((CSng(height)) / openGLHeight)
                openGLESImageProperties_.f_scaleY = openGLESImageProperties_.f_scaleY2
                openGLESImageProperties_.f_scaleX = openGLESImageProperties_.f_scaleX * 0.75F
                openGLESImageProperties_.f_scaleY = openGLESImageProperties_.f_scaleY * 0.75F
                If (originalImage.getHeight() Mod 2) <> 0 Then
                    openGLESImageProperties_.f_scaleX2 = openGLESImageProperties_.f_scaleX2 + (1.0F / openGLWidth)
                    openGLESImageProperties_.f_scaleY2 = openGLESImageProperties_.f_scaleY2 + (1.0F / openGLHeight)
                End If
                image_ = SwtOpenGLESImageBridge.asImage(openGLESImage_)
            Else
                image_ = originalImage
                Dim openGLESImage_ As OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(SwtOpenGLESImageBridge.addImage(Me.f_openGLUtil, image_))
                Dim openGLESImageProperties_ As OpenGLESImageProperties = openGLESImage_.f_openGLESImageProperties
                openGLESImageProperties_.f_scaleX2 = ((CSng(width)) / openGLESImage_.getWidth())
                openGLESImageProperties_.f_scaleX = openGLESImageProperties_.f_scaleX2
                openGLESImageProperties_.f_scaleY2 = ((CSng(height)) / openGLESImage_.getHeight())
                openGLESImageProperties_.f_scaleY = openGLESImageProperties_.f_scaleY2
                If JString.startsWith(image_.getName(), Me.f_INFORMATION) Then
                    openGLESImage_.f_openGLESImageTranslate = New OpenGLESDeviceImageTranslate()
                    Dim openGLESDeviceImageTranslate_ As OpenGLESDeviceImageTranslate = CType(openGLESImage_.f_openGLESImageTranslate, OpenGLESDeviceImageTranslate)
                    openGLESDeviceImageTranslate_.f_translateX = (displayInfoSingleton_.getLastWidth() / 1.4F) / openGLESImageProperties_.f_scaleX
                    openGLESDeviceImageTranslate_.f_translateY = (displayInfoSingleton_.getLastHeight() \ 4) / openGLESImageProperties_.f_scaleY
                    openGLESImageProperties_.f_scaleX = openGLESImageProperties_.f_scaleX * 0.25F
                    openGLESImageProperties_.f_scaleY = openGLESImageProperties_.f_scaleY * 0.25F
                Else
                    openGLESImageProperties_.f_scaleX = openGLESImageProperties_.f_scaleX * 0.75F
                    openGLESImageProperties_.f_scaleY = openGLESImageProperties_.f_scaleY * 0.75F
                    If JString.startsWith(image_.getName(), Me.f_LEADERBOARD) Then
                        openGLESImage_.f_openGLESImageTranslate = New OpenGLESDeviceImageTranslate()
                        Dim openGLESDeviceImageTranslate_ As OpenGLESDeviceImageTranslate = CType(openGLESImage_.f_openGLESImageTranslate, OpenGLESDeviceImageTranslate)
                        openGLESDeviceImageTranslate_.f_translateX = ((-(displayInfoSingleton_.getLastWidth())) \ 40) / openGLESImageProperties_.f_scaleX
                    End If
                    If JString.startsWith(image_.getName(), Me.f_LEADERBOARD) Then
                    Else
                        openGLESImageProperties_.f_scaleX = 1.0F
                        openGLESImageProperties_.f_scaleY = 1.0F
                    End If
                End If
                image_ = SwtOpenGLESImageBridge.asImage(openGLESImage_)
            End If
        Else
            If originalImage2.isMutable() AndAlso mutable Then
                Dim originalMutableImage As SwtMutableImage = CType(originalImage2, SwtMutableImage)
                If originalMutableImage.getImage() IsNot Nothing Then
                    Dim imageData2 As ImageData = originalMutableImage.f_image.getImageData()
                    Dim imageData_ As ImageData = imageData2.scaledTo(width, height)
                    image_ = New SwtMutableImage(SwtDeviceComponent.createImage(imageData_))
                Else
                    image_ = New SwtMutableImage(originalMutableImage.getName(), New PostLoadSwtMutableImageProcessor(originalMutableImage))
                End If
            Else
                Dim originalImmutableImage As SwtImmutableImage = CType(originalImage2, SwtImmutableImage)
                If originalImmutableImage.getImage() IsNot Nothing Then
                    Dim imageData2 As ImageData = originalImmutableImage.f_image.getImageData()
                    Dim imageData_ As ImageData = imageData2.scaledTo(width, height)
                    image_ = New SwtImmutableImage(originalImage.getName(), SwtDeviceComponent.createImage(imageData_))
                Else
                    image_ = New SwtImmutableImage(originalImmutableImage.getName(), New PostLoadSwtImmutableImageProcessor(originalImmutableImage))
                End If
            End If
            image_ = SwtOpenGLESImageBridge.addImage(Me.f_openGLUtil, image_)
        End If
        Return image_
        End Function
    

        Public Overridable Overloads Function createImageScale(ByVal originalImage As Image, ByVal canvasScale As Single, ByVal resize As Boolean) As Image
        If Not (Me.f_features.isFeature(Me.f_gameFeatureFactory.f_POST_IMAGE_LOADING_MODIFICATION)) Then
            Me.f_logUtil.putF(Me.f_NO_COPY, Me, Me.f_commonStrings.f_CONSTRUCTOR)
            Return originalImage
        End If
        Dim newWidth As Integer = JR.d2i((originalImage.getWidth() * canvasScale))
        Dim newHeight As Integer = JR.d2i((originalImage.getHeight() * canvasScale))
        If resize Then
            If newWidth < newHeight Then
                newWidth = newHeight
            End If
            If newHeight < newWidth Then
                newHeight = newWidth
            End If
        End If
        Dim image_ As Image = Me.createImageWH(originalImage, newWidth, newHeight, True)
        If image_.isMutable() Then
            Dim originalImageData As ImageData = (CType(originalImage.getImage(), Image)).getImageData()
            Dim mutableImage2 As SwtMutableImage = CType(image_, SwtMutableImage)
            Dim halfWidthDelta As Integer = (newWidth - originalImage.getWidth()) \ 2
            Dim halfHeightDelta As Integer = (newHeight - originalImage.getHeight()) \ 2
            Dim originalPixelArray As Integer() = New Integer((originalImage.getWidth() * originalImage.getHeight()) - 1) {}
            Dim newPixelArray As Integer() = New Integer((image_.getWidth() * image_.getHeight()) - 1) {}
            Dim width As Integer = originalImage.getWidth()
            Dim height As Integer = originalImage.getHeight()
            If True Then
            Dim i As Integer = 0
            Do While i < height
                originalImageData.getPixels(0, i, width, originalPixelArray, (i * width))
            jcontinue4:
                i += 1
            Loop
            End If
            jbreak4:
            If True Then
            Dim index As Integer = halfWidthDelta
            Do While index < width
                If True Then
                Dim index2 As Integer = halfHeightDelta
                Do While index2 < height
                    newPixelArray(index + (index2 * width)) = originalPixelArray((index - halfWidthDelta) + ((index2 - halfHeightDelta) * width))
                jcontinue6:
                    index2 += 1
                Loop
                End If
                jbreak6:
            jcontinue5:
                index += 1
            Loop
            End If
            jbreak5:
            Call (CType(mutableImage2.getImage(), Image)).getImageData().setPixels(0, 0, image_.getWidth(), newPixelArray, 0)
            Return image_
        Else
            Dim originalImmutableImage As SwtImmutableImage = CType(image_, SwtImmutableImage)
            Dim originalImageData As ImageData = (CType(originalImage.getImage(), Image)).getImageData()
            Dim halfWidthDelta As Integer = (newWidth - originalImage.getWidth()) \ 2
            Dim halfHeightDelta As Integer = (newHeight - originalImage.getHeight()) \ 2
            Dim originalPixelArray As Integer() = New Integer((originalImage.getWidth() * originalImage.getHeight()) - 1) {}
            Dim newPixelArray As Integer() = New Integer((image_.getWidth() * image_.getHeight()) - 1) {}
            Dim width As Integer = originalImage.getWidth()
            Dim height As Integer = originalImage.getHeight()
            If True Then
            Dim i As Integer = 0
            Do While i < height
                originalImageData.getPixels(0, i, width, originalPixelArray, (i * width))
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
            If True Then
            Dim index As Integer = halfWidthDelta
            Do While index < width
                If True Then
                Dim index2 As Integer = halfHeightDelta
                Do While index2 < height
                    newPixelArray(index + (index2 * width)) = originalPixelArray((index - halfWidthDelta) + ((index2 - halfHeightDelta) * width))
                jcontinue3:
                    index2 += 1
                Loop
                End If
                jbreak3:
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Call (CType(originalImmutableImage.getImage(), Image)).getImageData().setPixels(0, 0, image_.getWidth(), newPixelArray, 0)
            Return image_
        End If
        End Function
    End Class

End Namespace

