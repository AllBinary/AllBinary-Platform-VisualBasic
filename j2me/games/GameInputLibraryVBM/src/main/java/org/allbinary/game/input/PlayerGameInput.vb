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

    Public Class PlayerGameInput
        Inherits GameInput
        Implements GameKeyEventListenerInterface
        Public f_gameInputStrings As GameInputStrings
        Public f_playerInputId As Integer

        Private Sub jfields_PlayerGameInput()
            Me.f_gameInputStrings = GameInputStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal gameKeyEventList As BasicArrayList, ByVal removalGameKeyEventList As BasicArrayList, ByVal playerInputId As Integer)
            MyBase.New(gameKeyEventList, removalGameKeyEventList)
            Me.jfields_PlayerGameInput()
        
        Me.f_playerInputId = playerInputId
        End Sub
    

        Public Overridable Overloads Sub onPressGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        Me.add(gameKeyEvent_)
        Me.addForRemoval(gameKeyEvent_)
        End Sub
    

        Public Overridable Overloads Sub onDownGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        Me.add(gameKeyEvent_)
        End Sub
    

        Public Overridable Overloads Sub onDownKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        Me.add(gameKeyEvent_)
        Me.addForRemoval(gameKeyEvent_)
        End Sub
    

        Public Overridable Overloads Sub onDownKey(ByVal gameKeyEvent_ As Object)
        PreLogUtil.put(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START_LABEL).append(JR.toString(gameKeyEvent_))), Me, Me.f_gameInputStrings.f_ON_DOWN_GAME_KEY)
        End Sub
    

        Public Overridable Overloads Sub onUpGameKeyEvent(ByVal gameKeyEvent_ As GameKeyEvent)
        Me.addForRemoval(gameKeyEvent_)
        End Sub
    

        Public Overridable Overloads Sub onUpKeyEvent(ByVal gameKeyEvent_ As Object)
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Function getPlayerInputId() As Integer
        Return Me.f_playerInputId
        End Function

        Private Sub jimpl_DownGameKeyEventListenerInterface_onDownGameKeyEvent_1(ByVal jp0 As GameKeyEvent) Implements DownGameKeyEventListenerInterface.onDownGameKeyEvent
            Me.onDownGameKeyEvent(jp0)
        End Sub

        Private Sub jimpl_UpGameKeyEventListenerInterface_onUpGameKeyEvent_1(ByVal jp0 As GameKeyEvent) Implements UpGameKeyEventListenerInterface.onUpGameKeyEvent
            Me.onUpGameKeyEvent(jp0)
        End Sub

        Private Sub jimpl_PressGameKeyEventListenerInterface_onPressGameKeyEvent_1(ByVal jp0 As GameKeyEvent) Implements PressGameKeyEventListenerInterface.onPressGameKeyEvent
            Me.onPressGameKeyEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

