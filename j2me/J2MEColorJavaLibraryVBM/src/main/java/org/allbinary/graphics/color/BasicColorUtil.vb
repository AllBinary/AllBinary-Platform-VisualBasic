' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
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

    Public Class BasicColorUtil
        Public f_ZERO_ARRAY As BasicColor()
        Public f_ALPHA As Integer
        Public f_isAlpha As Boolean
        Public f_ffOpaque As Boolean
        Public Shared f_instance As BasicColorUtil

        Shared Sub New()
            BasicColorUtil.f_instance = New BasicColorUtil()
        End Sub

        Public Sub New()
            Me.jfields_BasicColorUtil()
        End Sub

        Private Sub jfields_BasicColorUtil()
            Me.f_ZERO_ARRAY = New BasicColor((0) - 1) {}
            Me.f_ALPHA = &HFF000000
            Me.f_isAlpha = True
            Me.f_ffOpaque = True
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicColorUtil
        Return BasicColorUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getRGB(ByVal red As Integer, ByVal green As Integer, ByVal blue As Integer) As Integer
        Dim value As Integer = 0
        If Me.f_isAlpha Then
            If Me.f_ffOpaque Then
                value = Me.f_ALPHA
            End If
        End If
        value = (red << 16) Or value
        value = (green << 8) Or value
        value = blue Or value
        Return value
        End Function
    

        Public Overridable Overloads Function getARGB(ByVal alphaValue As Integer, ByVal r As Integer, ByVal g As Integer, ByVal b As Integer) As Integer
        Return ((((alphaValue << 24) And Me.f_ALPHA) + ((r << 16) And &H00FF0000)) + ((g << 8) And &H0000FF00)) + (b And &H000000FF)
        End Function
    

        Public Overridable Overloads Function [get](ByVal alphaValue As Integer, ByVal color As Integer) As Integer
        Return ((alphaValue << 24) And Me.f_ALPHA) + color
        End Function
    

        Public Overridable Overloads Function invert(ByVal color As Integer) As Integer
        Return (&HFFFFFF - color) Or Me.f_ALPHA
        End Function
    End Class

End Namespace

