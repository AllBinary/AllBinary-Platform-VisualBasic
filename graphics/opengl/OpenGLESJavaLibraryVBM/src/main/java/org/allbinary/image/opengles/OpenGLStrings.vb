' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLStrings
        Public f_GL_ERROR_LABEL As String
        Public f_SET As String
        Public Shared f_instance As OpenGLStrings

        Shared Sub New()
            OpenGLStrings.f_instance = New OpenGLStrings()
        End Sub

        Public Sub New()
            Me.jfields_OpenGLStrings()
        End Sub

        Private Sub jfields_OpenGLStrings()
            Me.f_GL_ERROR_LABEL = "GLError: "
            Me.f_SET = "set(GL10)"
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLStrings
        Return OpenGLStrings.f_instance
        End Function
    End Class

End Namespace

