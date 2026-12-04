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
        Public f_imageUtil As ImageUtil
        Public f_colorArray As Integer()
        Public Shared f_instance As ImageModifierUtil

        Shared Sub New()
            ImageModifierUtil.f_instance = New ImageModifierUtil()
        End Sub

        Public Sub New()
            Me.jfields_ImageModifierUtil()
        End Sub

        Private Sub jfields_ImageModifierUtil()
            Me.f_imageUtil = ImageUtil.getInstance()
            Me.f_colorArray = New Integer((1) - 1) {}
        End Sub
    

        Public Shared Overloads Function getInstanceOrCreate() As ImageModifierUtil
        Return ImageModifierUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        End Sub
    

        Public Overridable Overloads Sub setColor(ByVal unusedOriginalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal basicColor_ As BasicColor)
        Dim newBufferedImage As BufferedImage = Me.f_imageUtil.getBufferedImage(image_)
        Dim r As Short = basicColor_.f_red
        Dim g As Short = basicColor_.f_green
        Dim b As Short = basicColor_.f_blue
        Dim width As Integer = image_.getWidth()
        Dim height As Integer = image_.getHeight()
        Dim colorModel As ColorModel = Nothing
        Dim dataElements As Object = Nothing
        Dim ax As Integer = 0
        Dim rx As Integer = 0
        Dim gx As Integer = 0
        Dim bx As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < width
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < height
                colorModel = newBufferedImage.getColorModel()
                dataElements = newBufferedImage.getRaster().getDataElements(index, index2, Nothing)
                ax = colorModel.getAlpha(dataElements)
                rx = colorModel.getRed(dataElements)
                gx = colorModel.getGreen(dataElements)
                bx = colorModel.getBlue(dataElements)
                If ((rx <> 0) OrElse (gx <> 0)) OrElse (bx <> 0) Then
                    newBufferedImage.setRGB(index, index2, (((ax << 24) Or (CInt(r) << 16)) Or (CInt(g) << 8)) Or CInt((b)))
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
        End Sub
    

        Public Overridable Overloads Sub changeColor(ByVal unusedOriginalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal basicColor_ As BasicColor)
        Dim newBufferedImage As BufferedImage = Me.f_imageUtil.getBufferedImage(image_)
        Dim MAX As Single = 255
        Dim r As Single = (CSng(basicColor_.f_red)) / MAX
        Dim g As Single = (CSng(basicColor_.f_green)) / MAX
        Dim b As Single = (CSng(basicColor_.f_blue)) / MAX
        Dim width As Integer = image_.getWidth()
        Dim height As Integer = image_.getHeight()
        Dim colorModel As ColorModel = Nothing
        Dim dataElements As Object = Nothing
        Dim ax As Integer = 0
        Dim rx As Integer = 0
        Dim gx As Integer = 0
        Dim bx As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < width
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < height
                colorModel = newBufferedImage.getColorModel()
                dataElements = newBufferedImage.getRaster().getDataElements(index, index2, Nothing)
                ax = colorModel.getAlpha(dataElements)
                rx = colorModel.getRed(dataElements)
                gx = colorModel.getGreen(dataElements)
                bx = colorModel.getBlue(dataElements)
                rx = JR.d2i(rx * r)
                gx = JR.d2i(gx * g)
                bx = JR.d2i(bx * b)
                newBufferedImage.setRGB(index, index2, (((ax << 24) Or (rx << 16)) Or (gx << 8)) Or (bx))
            jcontinue4:
                index2 += 1
            Loop
            End If
            jbreak4:
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overridable Overloads Sub setAlpha(ByVal unusedOriginalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal alphaInt As Integer)
        Dim alpha As SByte = CSByte(alphaInt)
        Dim newBufferedImage As BufferedImage = Me.f_imageUtil.getBufferedImage(image_)
        Dim width As Integer = image_.getWidth()
        Dim height As Integer = image_.getHeight()
        Dim raster As WritableRaster = newBufferedImage.getAlphaRaster()
        If True Then
        Dim index As Integer = 0
        Do While index < width
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < height
                raster.getPixel(index, index2, Me.f_colorArray)
                Me.f_colorArray(0) = CInt(alpha) And Me.f_colorArray(0)
                raster.setPixel(index, index2, Me.f_colorArray)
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
                Dim image_ As Image = ImageCreationUtil.getInstance().createImageWH(originalImage.getWidth(), originalImage.getHeight())
                image_.getGraphics().drawImage(originalImage, 0, 0, Anchor.f_TOP_LEFT)
                newImageArray(index) = image_
            jcontinue7:
                index += 1
            Loop
            End If
            jbreak7:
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

