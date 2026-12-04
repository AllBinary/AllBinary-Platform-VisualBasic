' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ScreenRelationalUtil
        Public Shared f_instance As ScreenRelationalUtil

        Shared Sub New()
            ScreenRelationalUtil.f_instance = New ScreenRelationalUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ScreenRelationalUtil
        Return ScreenRelationalUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getScaleImage(ByVal image_ As Image) As Single
        Return Me.getScaleWH(image_.getWidth(), image_.getHeight())
        End Function
    

        Public Overridable Overloads Function getScaleWH(ByVal aWidth As Integer, ByVal aHeight As Integer) As Single
        Return Me.getScaleWHA(aWidth, aHeight, 20)
        End Function
    

        Public Overridable Overloads Function getScaleWHA(ByVal aWidth As Integer, ByVal aHeight As Integer, ByVal add As Integer) As Single
        Dim displayInfoSingleton_ As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim last As Integer() = displayInfoSingleton_.getLast()
        Dim width As Single = CSng(last(displayInfoSingleton_.f_WIDTH))
        Dim height As Single = CSng(last(displayInfoSingleton_.f_HEIGHT))
        Dim largestSize As Single = width
        If largestSize < height Then
            largestSize = height
        End If
        Dim scale As Single = (largestSize) / aWidth
        Return scale
        End Function
    

        Public Overridable Overloads Function getScaledHeight(ByVal aWidth As Integer, ByVal aHeight As Integer) As Integer
        Return JR.d2i((Me.getScaleWH(aWidth, aHeight) * aHeight))
        End Function
    

        Public Overridable Overloads Function getScaledHeightAdd(ByVal aWidth As Integer, ByVal aHeight As Integer, ByVal add As Integer) As Integer
        Return JR.d2i((Me.getScaleWHA(aWidth, aHeight, add) * aHeight))
        End Function
    End Class

End Namespace

