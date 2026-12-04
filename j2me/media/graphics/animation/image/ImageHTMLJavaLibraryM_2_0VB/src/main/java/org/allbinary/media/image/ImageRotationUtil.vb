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
        Public f_playnUtil As HTMLPlaynUtil
        Public Shared f_instance As ImageRotationUtil

        Shared Sub New()
            ImageRotationUtil.f_instance = New ImageRotationUtil()
        End Sub

        Private Sub jfields_ImageRotationUtil()
            Me.f_playnUtil = HTMLPlaynUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageRotationUtil
        Return ImageRotationUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageRotationUtil()
        End Sub
    

        Public Overridable Overloads Function rotateImage(ByVal originalImage As Image, ByVal image_ As Image, ByVal totalAngle As Integer) As Image
        If image_.isMutable() Then
            Dim htmlImage As PlaynMutableImage = CType(image_, PlaynMutableImage)
            Dim canvasImage As ImageImpl = CType(htmlImage.getImage(), ImageImpl)
            Dim canvas_ As Canvas = Me.f_playnUtil.getCanvas(canvasImage)
            canvas_.save()
            canvas_.clear()
            canvas_.translate(originalImage.getWidth() \ 2, originalImage.getHeight() \ 2)
            Dim image2 As Image = Me.rotateImageCanvasSurface(originalImage, image_, canvas_, totalAngle)
            Me.drawImage(originalImage, image_, canvas_)
            canvas_.restore()
            Return image2
        Else
            Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Function rotateImageCanvasSurfaceClear(ByVal originalImage As Image, ByVal image_ As Image, ByVal canvasSurface As Canvas, ByVal totalAngle As Integer) As Image
        If image_.isMutable() Then
            canvasSurface.translate((-(originalImage.getWidth())) \ 2, (-(originalImage.getHeight())) \ 2)
            canvasSurface.clear()
            canvasSurface.translate(originalImage.getWidth() \ 2, originalImage.getHeight() \ 2)
            Return Me.rotateImageCanvasSurface(originalImage, image_, canvasSurface, totalAngle)
        Else
            Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Function rotateImageCanvasSurface(ByVal originalImage As Image, ByVal image_ As Image, ByVal canvasSurface As Canvas, ByVal totalAngle As Integer) As Image
        If image_.isMutable() Then
            canvasSurface.rotate(CSng(JMath.toRadians(totalAngle)))
            Return image_
        Else
            Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Sub drawImage(ByVal originalImage As Image, ByVal image_ As Image, ByVal canvasSurface As Canvas)
        Dim originalPlayNImage As CoreImage = Nothing
        If originalImage.isMutable() Then
            Dim originalHTMLImage As PlaynMutableImage = CType(originalImage, PlaynMutableImage)
            originalPlayNImage = CType(originalHTMLImage.getImage(), CoreImage)
        Else
            Dim originalHTMLImage As PlaynImmutableImage = CType(originalImage, PlaynImmutableImage)
            originalPlayNImage = CType(originalHTMLImage.getImage(), CoreImage)
        End If
        canvasSurface.draw(originalPlayNImage, (-(originalImage.getWidth())) \ 2, (-(originalImage.getHeight())) \ 2)
        End Sub
    

        Public Overridable Overloads Function createRotatedImage(ByVal originalImage As Image, ByVal rotationInDegrees As Integer) As Image
        Dim image_ As Image = ImageCreationUtil.getInstance().createImageWH(originalImage.getWidth(), originalImage.getHeight())
        Dim rotatedImage As Image = Me.rotateImage(originalImage, image_, rotationInDegrees)
        If rotatedImage Is Nothing Then
            Throw JR.toThrow(New JException("Not Mutable"))
        End If
        Return rotatedImage
        End Function
    End Class

End Namespace

