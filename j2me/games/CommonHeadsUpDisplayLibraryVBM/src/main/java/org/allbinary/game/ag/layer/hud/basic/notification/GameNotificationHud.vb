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

    Public Class GameNotificationHud
        Inherits BasicHud
        Implements GameNotificationListenerInterface
        Public f_METHOD_NAME As String
        Public f_lastGameNotificationEvent As GameNotificationEvent
        Public Shared f_NULL_GAME_NOTIFICATION As GameNotificationHud

        Shared Sub New()
            GameNotificationHud.f_NULL_GAME_NOTIFICATION = New GameNotificationHud(BasicHudFactory.getInstance().f_TOPCENTER, BasicHudFactory.getInstance().f_HORIZONTAL, 0, BasicColorFactory.getInstance().f_RED)
        End Sub

        Private Sub jfields_GameNotificationHud()
            Me.f_METHOD_NAME = "onGameNotificationEvent"
            Me.f_lastGameNotificationEvent = GameNotification.f_NULL_GAME_NOTIFICATION_EVENT
        End Sub
    

        Public Sub New(ByVal location As Integer, ByVal direction As Integer, ByVal bufferZone As Integer, ByVal basicColor_ As BasicColor)
            MyBase.New(location, direction, bufferZone, basicColor_)
            Me.jfields_GameNotificationHud()
        
        End Sub
    

        Public Overloads Overrides Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onGameNotificationEvent(ByVal gameNotificationEvent_ As GameNotificationEvent)
        If Not JR.same(Me.f_lastGameNotificationEvent, gameNotificationEvent_) Then
            Me.f_lastGameNotificationEvent = gameNotificationEvent_
            Me.f_logUtil.putF(gameNotificationEvent_.getString(), Me, Me.f_METHOD_NAME)
        End If
        Me.add(gameNotificationEvent_.getString(), gameNotificationEvent_.getSeconds(), gameNotificationEvent_.getBasicColorP(), gameNotificationEvent_.getPermanent())
        End Sub
    

        Public Overridable Overloads Sub add(ByVal string_ As String, ByVal seconds As Object, ByVal basicColor_ As BasicColor, ByVal permanent As Object)
        End Sub
    

        Public Overridable Overloads Sub processTick()
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub clear()
        End Sub

        Private Sub jimpl_GameNotificationListenerInterface_onGameNotificationEvent_1(ByVal jp0 As GameNotificationEvent) Implements GameNotificationListenerInterface.onGameNotificationEvent
            Me.onGameNotificationEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

