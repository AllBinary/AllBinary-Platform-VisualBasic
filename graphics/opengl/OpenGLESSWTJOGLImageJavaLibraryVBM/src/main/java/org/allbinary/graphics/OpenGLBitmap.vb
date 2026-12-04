' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLBitmap
        Inherits PlatformBitmapBase
        Public f_image As Image
    

        Public Sub New(ByVal bitmap As Object)
        Me.f_image = CType(bitmap, Image)
        End Sub
    

        Public Overloads Overrides Function getImage() As Image
        Return Me.f_image
        End Function
    

        Public Overridable Overloads Function getDepth() As Integer
        If Me.f_image.isMutable() Then
            Dim mutableImage_ As SwtMutableImage = CType(Me.f_image, SwtMutableImage)
            Return mutableImage_.getDepth()
        Else
            Dim immutableImage As SwtImmutableImage = CType(Me.f_image, SwtImmutableImage)
            Return immutableImage.getDepth()
        End If
        End Function
    

        Public Overridable Overloads Sub getPixels(ByVal pixels As Integer(), ByVal offset As Integer, ByVal stride As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        If Me.f_image.isMutable() Then
            Dim mutableImage_ As SwtMutableImage = CType(Me.f_image, SwtMutableImage)
            mutableImage_.getRGB(pixels, offset, stride, x, y, width, height)
        Else
            Dim immutableImage As SwtImmutableImage = CType(Me.f_image, SwtImmutableImage)
            immutableImage.getRGB(pixels, offset, stride, x, y, width, height)
        End If
        End Sub
    

        Public Overridable Overloads Sub setPixels(ByVal pixels As Integer(), ByVal offset As Integer, ByVal stride As Integer, ByVal x As Integer, ByVal y As Integer, ByVal width As Integer, ByVal height As Integer)
        Me.f_image.setRGB2(pixels, offset, height, x, y, width, height)
        End Sub
    

        Public Overloads Overrides Function getWidth() As Integer
        Return Me.f_image.getWidth()
        End Function
    

        Public Overloads Overrides Function getHeight() As Integer
        Return Me.f_image.getHeight()
        End Function
    

        Public Overridable Overloads Sub recycle()
        DisposalUtil.getInstance().disposeImage(Me.f_image)
        End Sub
    End Class

End Namespace

