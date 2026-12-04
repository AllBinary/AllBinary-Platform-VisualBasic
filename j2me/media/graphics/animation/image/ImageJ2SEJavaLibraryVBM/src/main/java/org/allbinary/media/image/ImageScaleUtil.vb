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
        Public f_imageUtil As ImageUtil
        Public f_imageJ2SEUtil As ImageJ2SEUtil
        Public f_imageCreationUtil As ImageCreationUtil
        Public Shared f_instance As ImageScaleUtil

        Shared Sub New()
            ImageScaleUtil.f_instance = New ImageScaleUtil()
        End Sub

        Private Sub jfields_ImageScaleUtil()
            Me.f_imageUtil = ImageUtil.getInstance()
            Me.f_imageJ2SEUtil = ImageJ2SEUtil.getInstance()
            Me.f_imageCreationUtil = ImageCreationUtil.getInstance()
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
        Dim width As Integer = originalImage.getWidth()
        Dim height As Integer = originalImage.getHeight()
        Dim scaleX As Single = scaleNominatorX / scaleDenominatorX
        Dim scaleY As Single = scaleNominatorY / scaleDenominatorY
        Dim image_ As Image = Nothing
        If cached Then
            image_ = imageCache_.[get](JR.getClass(Me), JR.d2i((width * scaleX)), JR.d2i((height * scaleY)))
        Else
            image_ = imageCache_.[get]("createImage", JR.d2i((width * scaleX)), JR.d2i((height * scaleY)))
        End If
        Me.scale(originalImage, image_, scaleX, scaleY, True)
        Return image_
        End Function
    

        Public Overridable Overloads Sub scale2(ByVal originalImage As Image, ByVal originalImageArray As Image(), ByVal ximageToShowArray As Image(), ByVal unused As Integer, ByVal scaleX As Single, ByVal scaleY As Single, ByVal maxScaleX As Single, ByVal maxScaleY As Single)
        If ((maxScaleX * originalImage.getWidth()) > originalImageArray(0).getWidth()) OrElse ((maxScaleY * originalImage.getHeight()) > originalImageArray(0).getHeight()) Then
            originalImageArray(0) = Me.f_imageCreationUtil.createImage(originalImage.getWidth(), originalImage.getHeight(), maxScaleX, maxScaleY)
        End If
        Me.scale(originalImage, originalImageArray(0), scaleX, scaleY, False)
        End Sub
    

        Public Overridable Overloads Sub scale(ByVal originalImage As Image, ByVal newMaxSizeImage As Image, ByVal scaleX As Single, ByVal scaleY As Single, ByVal clear As Boolean)
        Dim bufferedImage As BufferedImage = Me.f_imageUtil.getBufferedImage(originalImage)
        Dim newBufferedImage As BufferedImage = Me.f_imageUtil.getBufferedImage(newMaxSizeImage)
        Dim at As AffineTransform = AffineTransform.getScaleInstance(scaleX, scaleY)
        Dim g As Graphics2D = newBufferedImage.createGraphics()
        If clear Then
            g.setBackground(Me.f_imageJ2SEUtil.f_TRANSPARENT_COLOR)
            g.clearRect(0, 0, newBufferedImage.getWidth(), newBufferedImage.getHeight())
        End If
        g.drawRenderedImage(bufferedImage, at)
        g.dispose()
        End Sub
    End Class

End Namespace

