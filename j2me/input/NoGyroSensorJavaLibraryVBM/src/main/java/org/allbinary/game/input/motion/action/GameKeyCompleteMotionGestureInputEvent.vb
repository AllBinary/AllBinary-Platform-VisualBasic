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

    Public Class GameKeyCompleteMotionGestureInputEvent
        Inherits CompleteMotionGestureInputEvent
        Implements GameKeyEventSourceInterface
        Public f_gameKey As GameKey
        Public f_gameKeyEvent As GameKeyEvent

        Private Sub jfields_GameKeyCompleteMotionGestureInputEvent()
            Me.f_gameKey = GameKey.f_NULL_GAME_KEY
            Me.f_gameKeyEvent = GameKeyEvent.f_NONE
        End Sub
    

        Public Sub New(ByVal name As String, ByVal motionGestureInput_ As MotionGestureInput, ByVal inputToGameKeyMapping_ As InputToGameKeyMapping)
            MyBase.New(name, motionGestureInput_)
            Me.jfields_GameKeyCompleteMotionGestureInputEvent()
        
        End Sub
    

        Public Overridable Overloads Function getSourceId() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Sub update()
        End Sub
    

        Public Overridable Overloads Sub setGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        Me.f_gameKeyEvent = gameKeyEvent_
        End Sub
    

        Public Overridable Overloads Function getGameKeyEvent() As GameKeyEvent
        Return Me.f_gameKeyEvent
        End Function
    

        Public Overridable Overloads Sub setGameKey(ByVal gameKey_ As GameKey)
        Me.f_gameKey = gameKey_
        End Sub
    

        Public Overridable Overloads Function getGameKey() As GameKey
        Return Me.f_gameKey
        End Function

        Private Function jimpl_GameKeyEventSourceInterface_getSourceId_1() As Integer Implements GameKeyEventSourceInterface.getSourceId
            Return Me.getSourceId()
        End Function
    End Class

End Namespace

