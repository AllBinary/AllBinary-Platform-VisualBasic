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

    Public Class GraphicsStrings
        Public f_ANIMATION As String
        Public f_ANGLE As String
        Public f_MOVEMENT_ANGLE As String
        Public f_ROTATION As String
        Public f_OPACITY As String
        Public f_HTML As String
        Public f_WIDTH As String
        Public f_HEIGHT As String
        Public Shared f_instance As GraphicsStrings

        Shared Sub New()
            GraphicsStrings.f_instance = New GraphicsStrings()
        End Sub

        Public Sub New()
            Me.jfields_GraphicsStrings()
        End Sub

        Private Sub jfields_GraphicsStrings()
            Me.f_ANIMATION = "animation"
            Me.f_ANGLE = "angle"
            Me.f_MOVEMENT_ANGLE = "movement_angle"
            Me.f_ROTATION = "rotation"
            Me.f_OPACITY = "opacity"
            Me.f_HTML = "HTML"
            Me.f_WIDTH = "width"
            Me.f_HEIGHT = "height"
        End Sub
    

        Public Shared Overloads Function getInstance() As GraphicsStrings
        Return GraphicsStrings.f_instance
        End Function
    End Class

End Namespace

