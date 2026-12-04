' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class EnableFacesShaderOpenGLProcessor
        Inherits ObjectThreedOpenGLProcessor
        Public Shared f_instance As EnableFacesShaderOpenGLProcessor

        Shared Sub New()
            EnableFacesShaderOpenGLProcessor.f_instance = New EnableFacesShaderOpenGLProcessor()
        End Sub
    

        Public Shared Overloads Function getInstance() As EnableFacesShaderOpenGLProcessor
        Return EnableFacesShaderOpenGLProcessor.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal gl_ As GL10, ByVal anyType As Object)
        End Sub
    End Class

End Namespace

