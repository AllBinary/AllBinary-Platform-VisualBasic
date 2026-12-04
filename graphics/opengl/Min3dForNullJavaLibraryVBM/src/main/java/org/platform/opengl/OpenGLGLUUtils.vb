' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLGLUUtils
        Public Shared f_instance As OpenGLGLUUtils

        Shared Sub New()
            OpenGLGLUUtils.f_instance = New OpenGLGLUUtils()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLGLUUtils
        Return OpenGLGLUUtils.f_instance
        End Function
    

        Public Overridable Overloads Function makeByteBuffer(ByVal bmp As OpenGLBitmap, ByVal flip As Boolean) As ByteBuffer
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub texImage2D(ByVal gl_ As GL10, ByVal glVersion As String, ByVal target As Integer, ByVal level As Integer, ByVal generateMipMap As Boolean, ByVal openGLESImage_ As OpenGLESImage, ByVal border As Integer, ByVal flip As Boolean)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub texImage2D(ByVal gl_ As GL10, ByVal glVersion As String, ByVal target As Integer, ByVal level As Integer, ByVal generateMipMap As Boolean, ByVal bitmap As OpenGLBitmap, ByVal border As Integer, ByVal flip As Boolean)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    End Class

End Namespace

