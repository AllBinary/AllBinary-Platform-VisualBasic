' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLBitmap
        Inherits PlatformBitmapBase
        Public f_bitmap As Bitmap
    

        Public Sub New(ByVal bitmap As Object)
        Me.f_bitmap = CType(bitmap, Bitmap)
        End Sub
    

        Public Overridable Overloads Sub getPixels(ByVal pixels As Integer(), ByVal offset As Integer, ByVal stride As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        Me.f_bitmap.getPixels(pixels, offset, stride, x, y, width, height)
        End Sub
    

        Public Overridable Overloads Sub setPixels(ByVal pixels As Integer(), ByVal offset As Integer, ByVal stride As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        Me.f_bitmap.setPixels(pixels, offset, stride, x, y, width, height)
        End Sub
    

        Public Overloads Overrides Function getWidth() As Integer
        Return Me.f_bitmap.getWidth()
        End Function
    

        Public Overloads Overrides Function getHeight() As Integer
        Return Me.f_bitmap.getHeight()
        End Function
    

        Public Overridable Overloads Sub recycle()
        Me.f_bitmap.recycle()
        End Sub
    End Class

End Namespace

