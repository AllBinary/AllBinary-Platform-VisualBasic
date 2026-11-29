' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLThreadUtil
        Public Shared f_instance As OpenGLThreadUtil

        Shared Sub New()
            OpenGLThreadUtil.f_instance = New OpenGLThreadUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLThreadUtil
        Return OpenGLThreadUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub [set](ByVal glSurfaceView As Object)
        End Sub
    

        Public Overridable Overloads Sub onPause()
        End Sub
    

        Public Overridable Overloads Sub onResume()
        End Sub
    End Class

End Namespace

