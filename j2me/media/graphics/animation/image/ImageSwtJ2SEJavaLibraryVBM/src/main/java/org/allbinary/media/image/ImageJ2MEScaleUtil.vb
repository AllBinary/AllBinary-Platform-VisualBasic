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
        Dim scaledImage As Image = ImageCopyUtil.getInstance().createImageWH(image_, width, height, True)
        Return scaledImage
        End Function
    End Class

End Namespace

