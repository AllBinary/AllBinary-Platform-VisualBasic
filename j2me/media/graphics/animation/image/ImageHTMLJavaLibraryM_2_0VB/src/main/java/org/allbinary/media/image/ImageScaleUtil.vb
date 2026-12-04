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
        Public f_playnUtil As HTMLPlaynUtil
        Public Shared f_instance As ImageScaleUtil

        Shared Sub New()
            ImageScaleUtil.f_instance = New ImageScaleUtil()
        End Sub

        Private Sub jfields_ImageScaleUtil()
            Me.f_playnUtil = HTMLPlaynUtil.getInstance()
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
        Dim scaleX As Single = scaleNominatorX / scaleDenominatorX
        Dim scaleY As Single = scaleNominatorY / scaleDenominatorY
        Return Me.createImage(imageCache_, originalImage, scaleX, scaleY, cached)
        End Function
    

        Public Overridable Overloads Function createImage(ByVal imageCache_ As ImageCache, ByVal originalImage As Image, ByVal scaleX As Single, ByVal scaleY As Single, ByVal cached As Boolean) As Image
        Return Me.createImageInternal(originalImage, scaleX, scaleY)
        End Function
    

        Public Overridable Overloads Function createImageInternal(ByVal originalImage As Image, ByVal scaleX As Single, ByVal scaleY As Single) As Image
        Dim image_ As Image = ImageCreationUtil.getInstance().createImageWH(JR.d2i((originalImage.getWidth() * scaleX)), JR.d2i((originalImage.getHeight() * scaleY)))
        If image_.isMutable() Then
            Dim originalPlayNImage As CoreImage = Nothing
            If originalImage.isMutable() Then
                Dim originalHTMLImage As PlaynMutableImage = CType(originalImage, PlaynMutableImage)
                originalPlayNImage = CType(originalHTMLImage.getImage(), CoreImage)
            Else
                Dim originalHTMLImage As PlaynImmutableImage = CType(originalImage, PlaynImmutableImage)
                originalPlayNImage = CType(originalHTMLImage.getImage(), CoreImage)
            End If
            Dim htmlImage As PlaynMutableImage = CType(image_, PlaynMutableImage)
            Dim canvasImage As ImageImpl = CType(htmlImage.getImage(), ImageImpl)
            Dim canvas_ As Canvas = Me.f_playnUtil.getCanvas(canvasImage)
            canvas_.drawScale(originalPlayNImage, 0, 0, image_.getWidth(), image_.getHeight(), 0, 0, originalImage.getWidth(), originalImage.getHeight())
            Return image_
        Else
            Throw JR.toThrow(New JException("Not Mutable"))
        End If
        End Function
    End Class

End Namespace

