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

    Public Class ImageUtil
        Public f_commonStrings As CommonStrings
        Public f_commonSeps As CommonSeps
        Public f_IIOIMAGE_POOL_NAME As String
        Public f_CREATE_BUFFERED_IMAGE As String
        Public Shared f_instance As ImageUtil

        Shared Sub New()
            ImageUtil.f_instance = New ImageUtil()
        End Sub

        Private Sub jfields_ImageUtil()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_IIOIMAGE_POOL_NAME = "IIOIMAGE_POOL_NAME"
            Me.f_CREATE_BUFFERED_IMAGE = "createBufferedImage"
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageUtil
        Return ImageUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageUtil()
        End Sub
    

        Public Overloads Function getDefaultConfiguration() As GraphicsConfiguration
        Dim ge As GraphicsEnvironment = GraphicsEnvironment.getLocalGraphicsEnvironment()
        Dim gd As GraphicsDevice = ge.getDefaultScreenDevice()
        Return gd.getDefaultConfiguration()
        End Function
    

        Public Overridable Overloads Function create(ByVal width As Integer, ByVal height As Integer) As BufferedImage
        Dim graphicsConfiguration As GraphicsConfiguration = Me.getDefaultConfiguration()
        Return graphicsConfiguration.createCompatibleImage(width, height, Transparency.f_TRANSLUCENT)
        End Function
    

        Public Overridable Overloads Function createBufferedImageForResize(ByVal bufferedImageArray As BufferedImage(), ByVal percent As Integer, ByVal scale As Boolean) As BufferedImage()
        Dim size As Integer = bufferedImageArray.Length
        Dim scaledBufferedImageArray As BufferedImage() = New BufferedImage((size) - 1) {}
        Dim bufferedImage As BufferedImage = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            bufferedImage = bufferedImageArray(index)
            Dim newWidth As Integer = ((bufferedImage.getWidth() * percent) \ 100)
            Dim newHeight As Integer = ((bufferedImage.getHeight() * percent) \ 100)
            scaledBufferedImageArray(index) = Me.createBufferedImage(bufferedImage, newWidth, newHeight, scale)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return scaledBufferedImageArray
        End Function
    

        Public Overridable Overloads Function createBufferedImage2(ByVal bufferedImageArray As BufferedImage(), ByVal percent As Single, ByVal scale As Boolean) As BufferedImage()
        Dim size As Integer = bufferedImageArray.Length
        Dim scaledBufferedImageArray As BufferedImage() = New BufferedImage((size) - 1) {}
        Dim bufferedImage As BufferedImage = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            bufferedImage = bufferedImageArray(index)
            Dim newWidth As Integer = JR.d2i((bufferedImage.getWidth() * percent))
            Dim newHeight As Integer = JR.d2i((bufferedImage.getHeight() * percent))
            scaledBufferedImageArray(index) = Me.createBufferedImage(bufferedImage, newWidth, newHeight, scale)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return scaledBufferedImageArray
        End Function
    

        Public Overridable Overloads Function createBufferedImage3(ByVal bufferedImageArray As BufferedImage(), ByVal width As Integer, ByVal height As Integer, ByVal scale As Boolean) As BufferedImage()
        Dim size As Integer = bufferedImageArray.Length
        Dim scaledBufferedImageArray As BufferedImage() = New BufferedImage((size) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < size
            scaledBufferedImageArray(index) = Me.createBufferedImage(bufferedImageArray(index), width, height, scale)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return scaledBufferedImageArray
        End Function
    

        Public Overridable Overloads Function createBufferedImageForSave(ByVal bufferedImage As BufferedImage, ByVal newWidth As Integer, ByVal newHeight As Integer) As BufferedImage
        Return Me.createBufferedImage(bufferedImage, newWidth, newHeight, True)
        End Function
    

        Public Overridable Overloads Function createBufferedImage(ByVal bufferedImage As BufferedImage, ByVal newWidth As Integer, ByVal newHeight As Integer, ByVal scale As Boolean) As BufferedImage
        Return Me.createBufferedImageAllowTranslate(bufferedImage, newWidth, newHeight, scale, False)
        End Function
    

        Public Overridable Overloads Function createBufferedImageAllowTranslate(ByVal bufferedImage As BufferedImage, ByVal newWidth As Integer, ByVal newHeight As Integer, ByVal scale As Boolean, ByVal allowTranslate As Boolean) As BufferedImage
        Dim width As Double = bufferedImage.getWidth()
        Dim height As Double = bufferedImage.getHeight()
        Dim d_newWidth As Double = newWidth
        Dim d_newHeight As Double = newHeight
        Dim widthRatio As Double = d_newWidth / width
        Dim heightRatio As Double = d_newHeight / height
        Dim ratioX As Double = 1.0R
        Dim ratioY As Double = 1.0R
        If scale Then
            ratioX = widthRatio
            ratioY = heightRatio
        End If
        Dim affineTransform As AffineTransform = AffineTransform.getScaleInstance(ratioX, ratioY)
        If (Not (scale)) AndAlso allowTranslate Then
            Dim dx As Double = (newWidth - width) / 2
            Dim dy As Double = (newHeight - height) / 2
            affineTransform.translate(dx, dy)
        End If
        Dim newBufferedImage As BufferedImage = New BufferedImage(newWidth, newHeight, BufferedImage.f_TYPE_INT_ARGB_PRE)
        Dim graphics_ As Graphics2D = newBufferedImage.createGraphics()
        graphics_.drawRenderedImage(bufferedImage, affineTransform)
        Return newBufferedImage
        End Function
    

        Public Overridable Overloads Function createBufferedImageWithLargerCanvas(ByVal bufferedImage As BufferedImage, ByVal newWidth As Integer, ByVal newHeight As Integer) As BufferedImage
        Dim width As Double = bufferedImage.getWidth()
        Dim height As Double = bufferedImage.getHeight()
        Dim d_newWidth As Double = newWidth
        Dim d_newHeight As Double = newHeight
        Dim widthRatio As Double = d_newWidth / width
        Dim heightRatio As Double = d_newHeight / height
        Dim dx2 As Integer = JR.d2i((newWidth - width))
        Dim dy2 As Integer = JR.d2i((newHeight - height))
        Dim dx As Integer = (dx2) \ 2
        Dim dy As Integer = (dy2) \ 2
        Dim dx4 As Integer = (dx2) \ 4
        Dim dy4 As Integer = (dy2) \ 4
        Dim newBufferedImage As BufferedImage = New BufferedImage(newWidth, newHeight, BufferedImage.f_TYPE_INT_ARGB_PRE)
        Dim graphics_ As Graphics2D = newBufferedImage.createGraphics()
        graphics_.drawImage(bufferedImage, dx4, dy4, Nothing)
        Return newBufferedImage
        End Function
    

        Public Overridable Overloads Function convertToBufferedImage(ByVal toolkitImage As Image) As BufferedImage
        If toolkitImage Is Nothing Then
            Return Nothing
        End If
        Dim bufferedImage As BufferedImage = New BufferedImage(toolkitImage.getWidth(Nothing), toolkitImage.getHeight(Nothing), BufferedImage.f_TYPE_INT_ARGB)
        Dim g2d As Graphics2D = bufferedImage.createGraphics()
        g2d.drawImage(toolkitImage, 0, 0, Nothing)
        g2d.dispose()
        Return bufferedImage
        End Function
    

        Public Overridable Overloads Function getBufferedImage(ByVal image_ As Image) As BufferedImage
        Dim bufferedImage As BufferedImage = Nothing
        If image_.isMutable() Then
            Dim j2seImage As J2SEMutableImage = CType(image_, J2SEMutableImage)
            bufferedImage = CType(j2seImage.getImage(), BufferedImage)
        Else
            Dim j2seImage As J2SEImmutableImage = CType(image_, J2SEImmutableImage)
            bufferedImage = CType(j2seImage.getImage(), BufferedImage)
        End If
        Return bufferedImage
        End Function
    

        Public Overridable Overloads Function toString(ByVal bufferedImage As BufferedImage) As String
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(" BufferedImage -")
        stringBuffer.append(commonLabels_.f_WIDTH_LABEL)
        stringBuffer.appendint(bufferedImage.getWidth())
        stringBuffer.append(commonLabels_.f_HEIGHT_LABEL)
        stringBuffer.appendint(bufferedImage.getHeight())
        stringBuffer.append(" Type: ")
        stringBuffer.appendint(bufferedImage.[getType]())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

