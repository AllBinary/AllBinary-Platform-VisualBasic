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

    Public Class OpenGLImageCacheFactory
        Public Shared f_IMAGE_CACHE As ImageCache

        Shared Sub New()
            OpenGLImageCacheFactory.f_IMAGE_CACHE = ImageCache.f_NULL_IMAGE_CACHE
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageCache
        Return OpenGLImageCacheFactory.f_IMAGE_CACHE
        End Function
    

        Public Shared Overloads Sub init()
        If OpenGLImageCacheFactory.f_IMAGE_CACHE Is Nothing Then
        End If
        End Sub
    End Class

End Namespace

