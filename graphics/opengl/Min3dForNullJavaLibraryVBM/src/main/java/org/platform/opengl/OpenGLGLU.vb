' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLGLU
        Public Shared f_instance As OpenGLGLU

        Shared Sub New()
            OpenGLGLU.f_instance = New OpenGLGLU()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLGLU
        Return OpenGLGLU.f_instance
        End Function
    

        Public Overridable Overloads Sub gluLookAt(ByVal gl_ As GL10, ByVal eyeX As Single, ByVal eyeY As Single, ByVal eyeZ As Single, ByVal centerX As Single, ByVal centerY As Single, ByVal centerZ As Single, ByVal upX As Single, ByVal upY As Single, ByVal upZ As Single)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function gluProject(ByVal gl_ As GL10, ByVal objX As Single, ByVal objY As Single, ByVal objZ As Single, ByVal model As Single(), ByVal modelOffset As Integer, ByVal project As Single(), ByVal projectOffset As Integer, ByVal view As Integer(), ByVal viewOffset As Integer, ByVal win As Single(), ByVal winOffset As Integer) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function gluUnProject(ByVal gl_ As GL10, ByVal winX As Single, ByVal winY As Single, ByVal winZ As Single, ByVal model As Single(), ByVal modelOffset As Integer, ByVal project As Single(), ByVal projectOffset As Integer, ByVal view As Integer(), ByVal viewOffset As Integer, ByVal obj As Single(), ByVal objOffset As Integer) As Integer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub glFrustumf(ByVal gl_ As GL10, ByVal lt As Single, ByVal rt As Single, ByVal btm As Single, ByVal top As Single, ByVal zNear As Single, ByVal zFar As Single)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    End Class

End Namespace

