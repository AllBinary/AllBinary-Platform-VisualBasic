' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2023 AllBinary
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

    Public Class ImageJ2MEScaleUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As ImageJ2MEScaleUtil

        Shared Sub New()
            ImageJ2MEScaleUtil.f_instance = New ImageJ2MEScaleUtil()
        End Sub

        Private Sub jfields_ImageJ2MEScaleUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageJ2MEScaleUtil
        Return ImageJ2MEScaleUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageJ2MEScaleUtil()
        End Sub
    

        Public Overridable Overloads Function scaleArray(ByVal images As Image(), ByVal width As Integer, ByVal height As Integer) As Image()
        Dim scaledImages As Image() = New Image((images.Length) - 1) {}
        If True Then
        Dim index As Integer = images.Length
        Do While (JR.preDec(index)) >= 0
            scaledImages(index) = Me.scale(images(index), width, height)
        jcontinue1:
        Loop
        End If
        jbreak1:
        Return scaledImages
        End Function
    

        Public Overridable Overloads Function scale(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer) As Image
        Dim originalPlayNImage As CoreImage = Nothing
        If image_.isMutable() Then
            Dim originalHTMLImage As PlaynMutableImage = CType(image_, PlaynMutableImage)
            originalPlayNImage = CType(originalHTMLImage.getImage(), CoreImage)
        Else
            Dim originalHTMLImage As PlaynImmutableImage = CType(image_, PlaynImmutableImage)
            originalPlayNImage = CType(originalHTMLImage.getImage(), CoreImage)
        End If
        Dim scaledImage As Image = Image.createImageWH(width, height)
        Dim htmlImage As PlaynMutableImage = CType(scaledImage, PlaynMutableImage)
        Dim scaledPlayNImage As ImageImpl = CType(htmlImage.getImage(), ImageImpl)
        Dim canvas_ As Canvas = (CType(PlayN.getInstance().graphics(), HtmlGraphics)).[get](CType(scaledPlayNImage, HtmlImage))
        canvas_.drawScale(originalPlayNImage, 0, 0, scaledImage.getWidth(), scaledImage.getHeight(), 0, 0, image_.getWidth(), image_.getHeight())
        Return scaledImage
        End Function
    End Class

End Namespace

