' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLBitmapFactory
        Inherits PlatformBitmapBaseFactory
        Public f_ARGB_8888 As OpenGLBitmapConfig
        Public Shared f_instance As OpenGLBitmapFactory

        Shared Sub New()
            OpenGLBitmapFactory.f_instance = New OpenGLBitmapFactory()
        End Sub

        Public Sub New()
            Me.jfields_OpenGLBitmapFactory()
        End Sub

        Private Sub jfields_OpenGLBitmapFactory()
            Me.f_ARGB_8888 = New OpenGLBitmapConfig(NullUtil.getInstance().f_NULL_OBJECT)
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLBitmapFactory
        Return OpenGLBitmapFactory.f_instance
        End Function
    

        Public Overridable Overloads Function createBitmap(ByVal width As Integer, ByVal height As Integer, ByVal config_ As OpenGLBitmapConfig) As OpenGLBitmap
        Return New OpenGLBitmap(NullUtil.getInstance().f_NULL_OBJECT)
        End Function
    

        Public Overridable Overloads Function decodeStream(ByVal inputStream_ As InputStream) As OpenGLBitmap
        Return New OpenGLBitmap(NullUtil.getInstance().f_NULL_OBJECT)
        End Function
    

        Public Overloads Overrides Function createBitmap(ByVal image_ As Image) As PlatformBitmapBase
        Return New OpenGLBitmap(NullUtil.getInstance().f_NULL_OBJECT)
        End Function
    End Class

End Namespace

