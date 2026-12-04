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

    Public Class BottomLimiter
        Public f_bottom As Integer
        Public f_deltaY As Integer
        Public f_lower As Integer
        Public f_higher As Integer
        Public Shared f_instance As BottomLimiter

        Shared Sub New()
            BottomLimiter.f_instance = New BottomLimiter()
        End Sub
    

        Public Shared Overloads Function getInstance() As BottomLimiter
        Return BottomLimiter.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal lower As Integer, ByVal higher As Integer)
        Me.f_lower = lower
        Me.f_higher = higher
        End Sub
    

        Public Overridable Overloads Sub update()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim gameAdState_ As GameAdState = GameAdStateFactory.getInstance().getCurrentInstance()
        If gameAdState_.isShowingAt() Then
            Me.f_deltaY = Me.f_higher
        Else
            Me.f_deltaY = Me.f_lower
        End If
        Me.f_bottom = displayInfo.getLastHeight() - Me.f_deltaY
        End Sub
    

        Public Overridable Overloads Function getDeltaY() As Integer
        Return Me.f_deltaY
        End Function
    

        Public Overridable Overloads Function getBottom() As Integer
        Return Me.f_bottom
        End Function
    End Class

End Namespace

