' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class OpenGLESImageProperties
        Public f_textureID As Integer
        Public f_scaleX As Single
        Public f_scaleY As Single
        Public f_scaleX2 As Single
        Public f_scaleY2 As Single
        Public f_angle As Integer
        Public f_redf As Single
        Public f_greenf As Single
        Public f_bluef As Single
        Public f_alphaf As Single

        Public Sub New()
            Me.jfields_OpenGLESImageProperties()
        End Sub

        Private Sub jfields_OpenGLESImageProperties()
            Me.f_textureID = -1
            Me.f_scaleX = 1.0F
            Me.f_scaleY = 1.0F
            Me.f_scaleX2 = 1.0F
            Me.f_scaleY2 = 1.0F
            Me.f_redf = 1.0F
            Me.f_greenf = 1.0F
            Me.f_bluef = 1.0F
            Me.f_alphaf = 1.0F
        End Sub
    End Class

End Namespace

