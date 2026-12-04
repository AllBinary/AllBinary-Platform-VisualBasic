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

    Public Class ImageToRotationImageArrayUtil
        Public Shared f_instance As ImageToRotationImageArrayUtil

        Shared Sub New()
            ImageToRotationImageArrayUtil.f_instance = New ImageToRotationImageArrayUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageToRotationImageArrayUtil
        Return ImageToRotationImageArrayUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function generate(ByVal image_ As Image, ByVal angleIncrement As Integer, ByVal totalAngle As Integer) As Image()
        Dim imageRotationUtil_ As ImageRotationUtil = ImageRotationUtil.getInstance()
        Dim totalFrames As Integer = totalAngle \ angleIncrement
        Dim imageArray As Image() = New Image((totalFrames) - 1) {}
        imageArray(0) = image_
        If True Then
        Dim index As Integer = 1
        Do While index < totalFrames
            imageArray(index) = imageRotationUtil_.createRotatedImage(image_, index * angleIncrement)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return imageArray
        End Function
    End Class

End Namespace

