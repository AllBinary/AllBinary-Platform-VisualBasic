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
    

        Public Overridable Overloads Sub setBasicColorP(ByVal basicColor As BasicColor)
        End Sub
    

        Public Overridable Overloads Sub setColor(ByVal unusedOriginalImage As Image, ByVal image As Image, ByVal imageIndex As Integer, ByVal basicColor As BasicColor)
        Dim newBufferedImage As Image = Nothing
        If image.isMutable() Then
            Dim swtImage As SwtMutableImage = CType(image, SwtMutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        Else
            Dim swtImage As SwtImmutableImage = CType(image, SwtImmutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        End If
        Dim r As Short = basicColor.f_red
        Dim g As Short = basicColor.f_green
        Dim b As Short = basicColor.f_blue
        Dim width As Integer = image.getWidth()
        Dim height As Integer = image.getHeight()
        Dim imageData As ImageData = newBufferedImage.getImageData()
        If imageData.f_depth = 24 Then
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
                    index3 = (index2 * imageData.f_bytesPerLine) + (index * 4)
                    rx = (imageData.f_data(index3) And &HFF) << 16
                    gx = (imageData.f_data(index3 + 1) And &HFF) << 8
                    bx = (imageData.f_data(index3 + 2) And &HFF)
                    If ((rx <> 0) OrElse (gx <> 0)) OrElse (bx <> 0) Then
                        imageData.f_data(index3) = CSByte(r)
                        imageData.f_data(index3 + 1) = CSByte(g)
                        imageData.f_data(index3 + 2) = CSByte(b)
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
    

        Public Overridable Overloads Sub changeColor(ByVal unusedOriginalImage As Image, ByVal image As Image, ByVal imageIndex As Integer, ByVal basicColor As BasicColor)
        If Me.f_features.isFeature(OpenGLFeatureFactory.getInstance().f_OPENGL) Then
            If image.[getType]() >= OpenGLESImage.f_TYPE Then
                Dim openGLESImage As OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(image)
                openGLESImage.f_imageProcessor = ModifierOpenGLESImageProcessor.getInstance()
                openGLESImage.f_openGLESImageProperties.f_redf = basicColor.getRedComponent()
                openGLESImage.f_openGLESImageProperties.f_greenf = basicColor.getGreenComponent()
                openGLESImage.f_openGLESImageProperties.f_bluef = basicColor.getBlueComponent()
                Return
            End If
        End If
        Dim newBufferedImage As Image = Nothing
        If image.isMutable() Then
            Dim swtImage As SwtMutableImage = CType(image, SwtMutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        Else
            Dim swtImage As SwtImmutableImage = CType(image, SwtImmutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        End If
        Dim MAX As Single = 255
        Dim r As Single = (CSng(basicColor.f_red)) / MAX
        Dim g As Single = (CSng(basicColor.f_green)) / MAX
        Dim b As Single = (CSng(basicColor.f_blue)) / MAX
        Dim rx As Integer = 0
        Dim gx As Integer = 0
        Dim bx As Integer = 0
        Dim imageData As ImageData = newBufferedImage.getImageData()
        If imageData.f_depth = 24 Then
            Dim size As Integer = imageData.f_data.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                rx = (imageData.f_data(index) And &HFF) << 16
                gx = (imageData.f_data(index + 1) And &HFF) << 8
                bx = (imageData.f_data(index + 2) And &HFF)
                rx = JR.d2i(rx * r)
                gx = JR.d2i(gx * g)
                bx = JR.d2i(bx * b)
                imageData.f_data(index) = CSByte(rx)
                imageData.f_data(index + 1) = CSByte(gx)
                imageData.f_data(index + 2) = CSByte(bx)
            jcontinue3:
                index = index + 4
            Loop
            End If
            jbreak3:
        End If
        End Sub
    

        Public Overridable Overloads Sub setAlpha(ByVal unusedOriginalImage As Image, ByVal image As Image, ByVal imageIndex As Integer, ByVal alphaInt As Integer)
        If Me.f_features.isFeature(OpenGLFeatureFactory.getInstance().f_OPENGL) Then
            If image.[getType]() >= OpenGLESImage.f_TYPE Then
                Dim openGLESImage As OpenGLESImage = SwtOpenGLESImageBridge.getOpenGLESImage(image)
                openGLESImage.f_imageProcessor = ModifierOpenGLESImageProcessor.getInstance()
                openGLESImage.f_openGLESImageProperties.f_alphaf = (CSng(alphaInt)) / 255.0F
                Return
            End If
        End If
        Me.setAlphaSWT(image, alphaInt)
        End Sub
    

        Public Overridable Overloads Sub setAlphaSWT(ByVal image As Image, ByVal alphaInt As Integer)
        Dim alpha As SByte = CSByte(alphaInt)
        Dim newBufferedImage As Image = Nothing
        If image.isMutable() Then
            Dim swtImage As SwtMutableImage = CType(image, SwtMutableImage)
            newBufferedImage = CType(swtImage.getImage(), Image)
        Else
            Dim swtImage As SwtImmutableImage = CType(image, SwtImmutableImage)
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
                Dim image As Image = Me.f_imageCopyUtil.createImage(originalImage)
                newImageArray(index) = image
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
            Dim commonStrings As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings.f_EXCEPTION, Me, "getImageArray", e)
            Return originalImageArray
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub handleImage(ByVal imageArray As Image(), ByVal index As Integer, ByVal image As Image)
        End Sub
    

        Public Overridable Overloads Sub reset()
        End Sub
    End Class

End Namespace

