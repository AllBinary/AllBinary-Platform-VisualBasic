' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLBitmap
        Inherits PlatformBitmapBase
        Public f_bitmap As Object
    

        Public Sub New(ByVal bitmap As Object)
        Me.f_bitmap = bitmap
        End Sub
    

        Public Overridable Overloads Sub getPixels(ByVal pixels As Integer(), ByVal offset As Integer, ByVal stride As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        End Sub
    

        Public Overridable Overloads Sub setPixels(ByVal pixels As Integer(), ByVal offset As Integer, ByVal stride As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        End Sub
    

        Public Overridable Overloads Sub recycle()
        End Sub
    End Class

End Namespace

