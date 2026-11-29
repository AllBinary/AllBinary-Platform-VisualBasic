' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLImageUtil
        Inherits OpenGLImageUtilBase
        Public Shared f_instance As OpenGLImageUtil

        Shared Sub New()
            OpenGLImageUtil.f_instance = New OpenGLImageUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As OpenGLImageUtil
        Return OpenGLImageUtil.f_instance
        End Function
    End Class

End Namespace

