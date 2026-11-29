' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot 
'   
Namespace AllBinary

    Public Class PlatformBitmapBase
        Public f_alpha As Integer
        Public f_basicColor As BasicColor
        Public Shared f_NULL_PLATFORM_BITMAP_BASE As PlatformBitmapBase

        Shared Sub New()
            PlatformBitmapBase.f_NULL_PLATFORM_BITMAP_BASE = New PlatformBitmapBase()
        End Sub

        Public Sub New()
            Me.jfields_PlatformBitmapBase()
        End Sub

        Private Sub jfields_PlatformBitmapBase()
            Me.f_alpha = 255
            Me.f_basicColor = BasicColorFactory.getInstance().f_NULL_COLOR
        End Sub
    

        Public Overridable Overloads Function getWidth() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getHeight() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getImage() As Image
        Return NullImage.f_NULL_IMAGE
        End Function
    End Class

End Namespace

