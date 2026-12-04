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
        Public f_imageJ2SERotationUtil As ImageJ2SERotationUtil
        Public Shared f_instance As ImageRotationUtil

        Shared Sub New()
            ImageRotationUtil.f_instance = New ImageRotationUtil()
        End Sub

        Private Sub jfields_ImageRotationUtil()
            Me.f_imageJ2SERotationUtil = ImageJ2SERotationUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageRotationUtil
        Return ImageRotationUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageRotationUtil()
        End Sub
    

        Public Overridable Overloads Sub rotateImage(ByVal originalImage As Image, ByVal image_ As Image, ByVal totalAngle As Integer)
        If image_.isMutable() Then
            Dim j2seImage As J2SEMutableImage = CType(image_, J2SEMutableImage)
            Dim newBufferedImage As BufferedImage = CType(j2seImage.getImage(), BufferedImage)
            Dim originalAwtImage As Image = Nothing
            If originalImage.isMutable() Then
                Dim originalJ2SEImage As J2SEMutableImage = CType(originalImage, J2SEMutableImage)
                originalAwtImage = CType(originalJ2SEImage.getImage(), Image)
            Else
                Dim originalJ2SEImage As J2SEImmutableImage = CType(originalImage, J2SEImmutableImage)
                originalAwtImage = CType(originalJ2SEImage.getImage(), Image)
            End If
            Me.f_imageJ2SERotationUtil.rotateImage(originalAwtImage, newBufferedImage, totalAngle)
        Else
            PreLogUtil.putOE("Not Mutable", Me, "getRotatedImage", New JException())
        End If
        End Sub
    

        Public Overridable Overloads Function createRotatedImage(ByVal originalImage As Image, ByVal rotationInDegrees As Integer) As Image
        Dim image_ As Image = ImageCreationUtil.getInstance().createImageWH(originalImage.getWidth(), originalImage.getHeight())
        If image_.isMutable() Then
            Dim originalAwtImage As Image = Nothing
            If originalImage.isMutable() Then
                Dim originalJ2SEImage As J2SEMutableImage = CType(originalImage, J2SEMutableImage)
                originalAwtImage = CType(originalJ2SEImage.getImage(), Image)
            Else
                Dim originalJ2SEImage As J2SEImmutableImage = CType(originalImage, J2SEImmutableImage)
                originalAwtImage = CType(originalJ2SEImage.getImage(), Image)
            End If
            Dim j2seImage As J2SEMutableImage = CType(image_, J2SEMutableImage)
            Dim newBufferedImage As BufferedImage = CType(j2seImage.getImage(), BufferedImage)
            Dim bufferedImage As BufferedImage = Me.f_imageJ2SERotationUtil.createRotatedImage(originalAwtImage, newBufferedImage, rotationInDegrees)
            Return image_
        Else
            Throw JR.toThrow(New JException("Not Mutable"))
        End If
        End Function
    End Class

End Namespace

