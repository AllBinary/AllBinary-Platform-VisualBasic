' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLUtil
        Public Shared f_instance As OpenGLUtil

        Shared Sub New()
            OpenGLUtil.f_instance = New OpenGLUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLUtil
        Return OpenGLUtil.f_instance
        End Function
    

        Public Overridable Overloads Function addImage(ByVal image_ As Image) As Image
        Return image_
        End Function
    

        Public Overridable Overloads Sub clear()
        End Sub
    

        Public Overridable Overloads Sub addRunnable(ByVal runnable_ As Runnable)
        End Sub
    End Class

End Namespace

