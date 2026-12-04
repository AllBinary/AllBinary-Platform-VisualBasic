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
        If True Then
        Dim index As Integer = 0
        Do While index < images.Length
            Dim image_ As Image = images(index)
            images(index) = ImageScaleUtil.getInstance().createImage2(GameFeatureImageCacheFactory.getInstance(), image_, (CSng(width)) / 2, CSng(image_.getWidth()), CSng(height), CSng(image_.getHeight()), False)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return images
        End Function
    

        Public Overridable Overloads Function scale(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer) As Image
        Return ImageScaleUtil.getInstance().createImage2(GameFeatureImageCacheFactory.getInstance(), image_, CSng(width), CSng(image_.getWidth()), CSng(height), CSng(image_.getHeight()), False)
        End Function
    End Class

End Namespace

