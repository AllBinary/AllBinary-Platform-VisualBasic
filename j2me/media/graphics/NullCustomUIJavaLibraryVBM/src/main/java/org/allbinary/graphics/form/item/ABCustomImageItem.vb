' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ABCustomImageItem
        Inherits ABCustomItem
        Public f_yOffset As Integer

        Private Sub jfields_ABCustomImageItem()
            Me.f_yOffset = 0
        End Sub
    

        Public Sub New(ByVal label As String, ByVal image As Image, ByVal layout As Integer, ByVal altText As String, ByVal basicColor As BasicColor, ByVal yOffset As Integer)
            MyBase.New(label, basicColor, basicColor)
            Me.jfields_ABCustomImageItem()
        
        End Sub
    

        Public Overloads Overrides Function getImage() As Image
        Return NullImage.f_NULL_IMAGE
        End Function
    End Class

End Namespace

