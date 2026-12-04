' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class ImageModifierUtil
        Public f_logUtil As LogUtil
        Public f_imageCopyUtil As ImageCopyUtil
        Public f_features As Features
        Public Shared f_instance As ImageModifierUtil

        Shared Sub New()
            ImageModifierUtil.f_instance = New ImageModifierUtil()
        End Sub

        Public Sub New()
            Me.jfields_ImageModifierUtil()
        End Sub

        Private Sub jfields_ImageModifierUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_imageCopyUtil = ImageCopyUtil.getInstance()
            Me.f_features = Features.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstanceOrCreate() As ImageModifierUtil
        Return ImageModifierUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        End Sub
    

        Public Overridable Overloads Sub setColor(ByVal unusedOriginalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal basicColor_ As BasicColor)
        Dim newBufferedImage As Image = Nothing
        If image_.isMutable() Then
            Dim swtImage As SwtMutableImage = CType(image_, SwtMutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        Else
            Dim swtImage As SwtImmutableImage = CType(image_, SwtImmutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        End If
        Dim r As Short = basicColor_.f_red
        Dim g As Short = basicColor_.f_green
        Dim b As Short = basicColor_.f_blue
        Dim width As Integer = image_.getWidth()
        Dim height As Integer = image_.getHeight()
        Dim imageData_ As ImageData = newBufferedImage.getImageData()
        If imageData_.f_depth = 24 Then
            Dim rx As Integer = 0
            Dim gx As Integer = 0
            Dim bx As Integer = 0
            Dim index3 As Integer = 0
            If True Then
            Dim index As Integer = 0
            Do While index < width
                If True Then
                Dim index2 As Integer = 0
                Do While index2 < height
                    index3 = (index2 * imageData_.f_bytesPerLine) + (index * 4)
                    rx = (imageData_.f_data(index3) And &HFF) << 16
                    gx = (imageData_.f_data(index3 + 1) And &HFF) << 8
                    bx = (imageData_.f_data(index3 + 2) And &HFF)
                    If ((rx <> 0) OrElse (gx <> 0)) OrElse (bx <> 0) Then
                        imageData_.f_data(index3) = CSByte(r)
                        imageData_.f_data(index3 + 1) = CSByte(g)
                        imageData_.f_data(index3 + 2) = CSByte(b)
                    End If
                jcontinue2:
                    index2 += 1
                Loop
                End If
                jbreak2:
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    

        Public Overridable Overloads Sub changeColor(ByVal unusedOriginalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal basicColor_ As BasicColor)
        If Me.f_features.isFeature(OpenGLFeatureFactory.getInstance().f_OPENGL) Then
            If image_.[getType]() >= OpenGLESImage.f_TYPE Then
                Dim openGLESImage_ As OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(image_)
                openGLESImage_.f_imageProcessor = ModifierOpenGLESImageProcessor.getInstance()
                openGLESImage_.f_openGLESImageProperties.f_redf = basicColor_.getRedComponent()
                openGLESImage_.f_openGLESImageProperties.f_greenf = basicColor_.getGreenComponent()
                openGLESImage_.f_openGLESImageProperties.f_bluef = basicColor_.getBlueComponent()
                Return
            End If
        End If
        Dim newBufferedImage As Image = Nothing
        If image_.isMutable() Then
            Dim swtImage As SwtMutableImage = CType(image_, SwtMutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        Else
            Dim swtImage As SwtImmutableImage = CType(image_, SwtImmutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        End If
        Dim MAX As Single = 255
        Dim r As Single = (CSng(basicColor_.f_red)) / MAX
        Dim g As Single = (CSng(basicColor_.f_green)) / MAX
        Dim b As Single = (CSng(basicColor_.f_blue)) / MAX
        Dim rx As Integer = 0
        Dim gx As Integer = 0
        Dim bx As Integer = 0
        Dim imageData_ As ImageData = newBufferedImage.getImageData()
        If imageData_.f_depth = 24 Then
            Dim size As Integer = imageData_.f_data.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                rx = (imageData_.f_data(index) And &HFF) << 16
                gx = (imageData_.f_data(index + 1) And &HFF) << 8
                bx = (imageData_.f_data(index + 2) And &HFF)
                rx = JR.d2i(rx * r)
                gx = JR.d2i(gx * g)
                bx = JR.d2i(bx * b)
                imageData_.f_data(index) = CSByte(rx)
                imageData_.f_data(index + 1) = CSByte(gx)
                imageData_.f_data(index + 2) = CSByte(bx)
            jcontinue3:
                index = index + 4
            Loop
            End If
            jbreak3:
        End If
        End Sub
    

        Public Overridable Overloads Sub setAlpha(ByVal unusedOriginalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal alphaInt As Integer)
        If Me.f_features.isFeature(OpenGLFeatureFactory.getInstance().f_OPENGL) Then
            If image_.[getType]() >= OpenGLESImage.f_TYPE Then
                Dim openGLESImage_ As OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(image_)
                openGLESImage_.f_imageProcessor = ModifierOpenGLESImageProcessor.getInstance()
                openGLESImage_.f_openGLESImageProperties.f_alphaf = (CSng(alphaInt)) / 255.0F
                Return
            End If
        End If
        Me.setAlphaSWT(image_, alphaInt)
        End Sub
    

        Public Overridable Overloads Sub setAlphaSWT(ByVal image_ As Image, ByVal alphaInt As Integer)
        Dim alpha As SByte = CSByte(alphaInt)
        Dim newBufferedImage As Image = Nothing
        If image_.isMutable() Then
            Dim swtImage As SwtMutableImage = CType(image_, SwtMutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        Else
            Dim swtImage As SwtImmutableImage = CType(image_, SwtImmutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        End If
        newBufferedImage.getImageData().f_alpha = alpha
        End Sub
    

        Public Overridable Overloads Function getImageArray(ByVal originalImageArray As Image()) As Image()
        Try
            Dim newImageArray As Image() = New Image((originalImageArray.Length) - 1) {}
            Dim size As Integer = newImageArray.Length
            Dim originalImage As Image = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                originalImage = originalImageArray(index)
                Dim image_ As Image = Me.f_imageCopyUtil.createImage(originalImage)
                newImageArray(index) = image_
            jcontinue4:
                index += 1
            Loop
            End If
            jbreak4:
            Return newImageArray
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings_.f_EXCEPTION, Me, "getImageArray", e)
            Return originalImageArray
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub handleImage(ByVal imageArray As Image(), ByVal index As Integer, ByVal image_ As Image)
        End Sub
    

        Public Overridable Overloads Sub reset()
        End Sub
    End Class

End Namespace

