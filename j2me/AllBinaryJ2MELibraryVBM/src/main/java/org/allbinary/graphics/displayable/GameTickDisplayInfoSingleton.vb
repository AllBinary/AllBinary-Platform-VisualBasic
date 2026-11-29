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

    Public Class GameTickDisplayInfoSingleton
        Public f_displayInfoSingleton As DisplayInfoSingleton
        Public f_lastWidth As Integer
        Public f_lastHeight As Integer
        Public f_lastHalfWidth As Integer
        Public f_lastHalfHeight As Integer
        Public Shared f_instance As GameTickDisplayInfoSingleton

        Shared Sub New()
            GameTickDisplayInfoSingleton.f_instance = New GameTickDisplayInfoSingleton()
        End Sub

        Public Sub New()
            Me.jfields_GameTickDisplayInfoSingleton()
        End Sub

        Private Sub jfields_GameTickDisplayInfoSingleton()
            Me.f_displayInfoSingleton = DisplayInfoSingleton.getInstance()
            Me.f_lastWidth = Me.f_displayInfoSingleton.getLastWidth()
            Me.f_lastHeight = Me.f_displayInfoSingleton.getLastHeight()
            Me.f_lastHalfWidth = Me.f_displayInfoSingleton.getLastHalfWidth()
            Me.f_lastHalfHeight = Me.f_displayInfoSingleton.getLastHalfHeight()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameTickDisplayInfoSingleton
        Return GameTickDisplayInfoSingleton.f_instance
        End Function
    

        Public Overridable Overloads Sub update()
        Me.f_lastWidth = Me.f_displayInfoSingleton.getLastWidth()
        Me.f_lastHeight = Me.f_displayInfoSingleton.getLastHeight()
        Me.f_lastHalfWidth = Me.f_displayInfoSingleton.getLastHalfWidth()
        Me.f_lastHalfHeight = Me.f_displayInfoSingleton.getLastHalfHeight()
        End Sub
    

        Public Overridable Overloads Function getLastWidth() As Integer
        Return Me.f_lastWidth
        End Function
    

        Public Overridable Overloads Function getLastHeight() As Integer
        Return Me.f_lastHeight
        End Function
    

        Public Overridable Overloads Function getLastHalfWidth() As Integer
        Return Me.f_lastHalfWidth
        End Function
    

        Public Overridable Overloads Function getLastHalfHeight() As Integer
        Return Me.f_lastHalfHeight
        End Function
    End Class

End Namespace

