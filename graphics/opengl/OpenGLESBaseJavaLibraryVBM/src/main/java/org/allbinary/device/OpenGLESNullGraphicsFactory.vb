' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLESNullGraphicsFactory
        Public Shared f_instance As OpenGLESGraphics

        Shared Sub New()
            OpenGLESNullGraphicsFactory.f_instance = New OpenGLESGraphics()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLESGraphics
        Return OpenGLESNullGraphicsFactory.f_instance
        End Function
    End Class

End Namespace

