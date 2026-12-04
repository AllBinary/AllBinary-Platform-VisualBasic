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

    Public Class ImageRotationUtil
        Public Shared f_instance As ImageRotationUtil

        Shared Sub New()
            ImageRotationUtil.f_instance = New ImageRotationUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageRotationUtil
        Return ImageRotationUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function createRotatedImage(ByVal originalImage As Image, ByVal rotationInDegrees As Integer) As Image
        Dim image_ As Image = ImageCreationUtil.getInstance().getInstance(originalImage.getWidth(), originalImage.getHeight())
        If image_.isMutable() Then
            Dim originalPlayNImage As Image = Nothing
            If originalImage.isMutable() Then
                Dim originalHTMLImage As PlaynMutableImage = CType(originalImage, PlaynMutableImage)
                originalPlayNImage = CType(originalHTMLImage.getImage(), Image)
            Else
                Dim originalHTMLImage As PlaynImmutableImage = CType(originalImage, PlaynImmutableImage)
                originalPlayNImage = CType(originalHTMLImage.getImage(), Image)
            End If
            Dim htmlImage As PlaynMutableImage = CType(image_, PlaynMutableImage)
            Dim canvasImage As CanvasImage = CType(htmlImage.getImage(), CanvasImage)
            Dim canvasSurface As CanvasSurface = htmlImage.getCanvasSurface(canvasImage)
            canvasSurface.translate(originalPlayNImage.width() \ 2, originalPlayNImage.height() \ 2)
            canvasSurface.rotate(CSng(JMath.toRadians(rotationInDegrees)))
            canvasSurface.drawImage(originalPlayNImage, (-(originalPlayNImage.width())) \ 2, (-(originalPlayNImage.height())) \ 2)
            Return image_
        Else
            Throw JR.toThrow(New JException("Not Mutable"))
        End If
        End Function
    End Class

End Namespace

