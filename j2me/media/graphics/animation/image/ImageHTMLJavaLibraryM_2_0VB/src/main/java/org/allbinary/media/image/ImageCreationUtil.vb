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

    Public Class ImageCreationUtil
        Public Shared f_instance As ImageCreationUtil

        Shared Sub New()
            ImageCreationUtil.f_instance = New ImageCreationUtil()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageCreationUtil
        Return ImageCreationUtil.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function createImageWH(ByVal width As Integer, ByVal height As Integer) As Image
        Dim image_ As Image = GameFeatureImageCacheFactory.getInstance().[get](JR.getClass(Me), width, height)
        Return image_
        End Function
    

        Public Overridable Overloads Function createImage(ByVal width As Integer, ByVal height As Integer, ByVal maxScaleX As Single, ByVal maxScaleY As Single) As Image
        Dim image_ As Image = GameFeatureImageCacheFactory.getInstance().[get](JR.getClass(Me), (JR.d2i((width * maxScaleX))) + 1, (JR.d2i((height * maxScaleY))) + 1)
        Return image_
        End Function
    End Class

End Namespace

