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

    Public Class GameNotification
        Public f_stringList As BasicArrayList
        Public f_timeList As BasicArrayList
        Public f_colorList As BasicArrayList
        Public Shared f_NULL_GAME_NOTIFICATION_EVENT As GameNotificationEvent

        Shared Sub New()
            GameNotification.f_NULL_GAME_NOTIFICATION_EVENT = New GameNotificationEvent(NullUtil.getInstance().f_NULL_OBJECT, StringUtil.getInstance().f_EMPTY_STRING, JR.boxInteger(0), BasicColorFactory.getInstance().f_RED, BooleanFactory.getInstance().f_FALSE)
        End Sub

        Public Sub New()
            Me.jfields_GameNotification()
        End Sub

        Private Sub jfields_GameNotification()
            Me.f_stringList = New BasicArrayListD()
            Me.f_timeList = New BasicArrayListD()
            Me.f_colorList = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal [string] As String, ByVal seconds As Object, ByVal basicColor As BasicColor)
        If Not (Me.f_stringList.contains([string])) Then
            Me.f_stringList.add([string])
            Me.f_timeList.add(seconds)
            Me.f_colorList.add(basicColor)
        End If
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_stringList.clear()
        Me.f_timeList.clear()
        Me.f_colorList.clear()
        End Sub
    

        Public Overridable Overloads Function getSize() As Integer
        Return Me.f_stringList.size()
        End Function
    End Class

End Namespace

