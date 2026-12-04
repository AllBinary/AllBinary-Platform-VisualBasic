' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLTextureFactory
        Inherits PlatformTextureBaseFactory
        Public f_gluUtils As OpenGLGLUUtils
        Public Shared f_instance As OpenGLTextureFactory

        Shared Sub New()
            OpenGLTextureFactory.f_instance = New OpenGLTextureFactory()
        End Sub

        Private Sub jfields_OpenGLTextureFactory()
            Me.f_gluUtils = OpenGLGLUUtils.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLTextureFactory
        Return OpenGLTextureFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_OpenGLTextureFactory()
        End Sub
    

        Public Overloads Overrides Sub load(ByVal gl_ As GL10, ByVal target As Integer, ByVal level As Integer, ByVal image_ As Image, ByVal border As Integer, ByVal flip As Boolean)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    End Class

End Namespace

