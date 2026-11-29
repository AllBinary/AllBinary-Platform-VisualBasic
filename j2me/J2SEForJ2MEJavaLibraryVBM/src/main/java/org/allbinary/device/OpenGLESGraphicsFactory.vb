' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLESGraphicsFactory

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getOpenGLESGraphicsInstance() As OpenGLESGraphics
        Return OpenGLESNullGraphicsFactory.getInstance()
        End Function
    End Class

End Namespace

