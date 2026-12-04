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

    Public Class OpenGLImageFactory
        Public Shared f_NULL_OPENGL_IMAGE_FACTORY As OpenGLImageFactory

        Shared Sub New()
            OpenGLImageFactory.f_NULL_OPENGL_IMAGE_FACTORY = New OpenGLImageFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal image_ As Image, ByVal bitmapFactory As PlatformBitmapBaseFactory, ByVal textureFactory As PlatformTextureBaseFactory) As Image
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

