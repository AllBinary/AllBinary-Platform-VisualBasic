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
        Public Shared f_instance As ImageJ2MEScaleUtil

        Shared Sub New()
            ImageJ2MEScaleUtil.f_instance = New ImageJ2MEScaleUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageJ2MEScaleUtil
        Return ImageJ2MEScaleUtil.f_instance
        End Function
    

        Public Sub New()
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
        Dim sourceWidth As Integer = image_.getWidth()
        Dim sourceHeight As Integer = image_.getHeight()
        Dim originalData As Integer() = New Integer((image_.getWidth() * image_.getHeight()) - 1) {}
        image_.getRGB(originalData, 0, image_.getWidth(), 0, 0, image_.getWidth(), image_.getHeight())
        Dim scaledData As Integer() = New Integer((width * height) - 1) {}
        Dim heightRatioFactor As Integer = (8 * sourceHeight) \ height
        Dim widthRatioFactor As Integer = (8 * sourceWidth) \ width
        Dim scaledIndex As Integer = scaledData.Length - 1
        Dim dx As Integer = 0
        Dim dy As Integer = 0
        If True Then
        Dim index As Integer = height
        Do While (JR.preDec(index)) >= 0
            dy = (index * heightRatioFactor) >> 3
            If True Then
            Dim index2 As Integer = width
            Do While (JR.preDec(index2)) >= 0
                dx = (index2 * widthRatioFactor) >> 3
                scaledData(JR.postDec(scaledIndex)) = originalData((sourceWidth * dy) + dx)
            jcontinue3:
            Loop
            End If
            jbreak3:
        jcontinue2:
        Loop
        End If
        jbreak2:
        Dim scaledImage As Image = Image.createRGBImage(scaledData, width, height, True)
        Return scaledImage
        End Function
    End Class

End Namespace

