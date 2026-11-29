' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class NullOpenGLProcessorFactory
        Public Shared f_instance As OpenGLProcessor

        Shared Sub New()
            NullOpenGLProcessorFactory.f_instance = New OpenGLProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLProcessor
        Return NullOpenGLProcessorFactory.f_instance
        End Function
    End Class

End Namespace

