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

    Public Class ImageModifierUtil
        Public f_paint As Paint

        Public Sub New()
            Me.jfields_ImageModifierUtil()
        End Sub

        Private Sub jfields_ImageModifierUtil()
            Me.f_paint = New Paint(Paint.f_ANTI_ALIAS_FLAG)
        End Sub
    

        Public Shared Overloads Function getInstanceOrCreate() As ImageModifierUtil
        Return New ImageModifierUtil()
        End Function
    

        Public Overridable Overloads Sub setColor(ByVal unusedOriginalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal basicColor_ As BasicColor)
        Me.f_paint.setColorFilter(New PorterDuffColorFilter(basicColor_.intValue(), PorterDuff.f_Mode.f_SRC_IN))
        End Sub
    

        Public Overridable Overloads Sub changeColor(ByVal unusedOriginalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal basicColor_ As BasicColor)
        Me.f_paint.setColorFilter(New PorterDuffColorFilter(basicColor_.intValue(), PorterDuff.f_Mode.f_SRC_IN))
        End Sub
    

        Public Overridable Overloads Sub setAlpha(ByVal originalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal alphaInt As Integer)
        If alphaInt <> Me.f_paint.getAlpha() Then
            Me.f_paint.setAlpha(alphaInt)
        End If
        End Sub
    

        Public Overridable Overloads Function getImageArray(ByVal originalImageArray As Image()) As Image()
        Return originalImageArray
        End Function
    

        Public Overridable Overloads Sub handleImage(ByVal imageArray As Image(), ByVal index As Integer, ByVal image_ As Image)
        End Sub
    

        Public Overridable Overloads Sub reset()
        End Sub
    End Class

End Namespace

