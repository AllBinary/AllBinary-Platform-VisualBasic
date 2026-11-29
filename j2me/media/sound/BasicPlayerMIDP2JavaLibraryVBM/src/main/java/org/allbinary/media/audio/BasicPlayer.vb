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

    Public Class BasicPlayer
        Implements Player, TimeBaseInterface, Controllable2
        Public f_listenersList As BasicArrayList
        Public f_timeBase As TimeBase
        Public f_stateP As Integer
        Public f_loopCountP As Integer
        Public Shared f_CONTROL_TYPE As String

        Shared Sub New()
            BasicPlayer.f_CONTROL_TYPE = "ToneControl"
        End Sub

        Private Sub jfields_BasicPlayer()
            Me.f_listenersList = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_BasicPlayer()
        Me.setLoopCount(0)
        Me.setState(Player.JStatic.f_UNREALIZED)
        End Sub
    

        Public Overridable Overloads Function getContentType() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overridable Overloads Function getControl(ByVal controlType As String) As Control
        Return New NullControl()
        End Function
    

        Public Overridable Overloads Function getControls() As Control()
        Return New Control((0) - 1) {}
        End Function
    

        Public Overridable Overloads Sub close()
        End Sub
    

        Public Overridable Overloads Sub addPlayerListener(ByVal playerListener As PlayerListener)
        If Not (Me.f_listenersList.contains(playerListener)) Then
            Me.f_listenersList.add(playerListener)
        End If
        End Sub
    

        Public Overridable Overloads Sub removePlayerListener(ByVal playerListener As PlayerListener)
        Me.f_listenersList.remove(playerListener)
        End Sub
    

        Public Overridable Overloads Function getState() As Integer
        Return Me.f_stateP
        End Function
    

        Public Overridable Overloads Sub setState(ByVal state As Integer)
        Me.f_stateP = state
        End Sub
    

        Public Overridable Overloads Function getDuration() As Long
        Return 0
        End Function
    

        Public Overridable Overloads Function getMediaTime() As Long
        Return 0
        End Function
    

        Public Overridable Overloads Function getTimeBase() As TimeBase
        Return Me.f_timeBase
        End Function
    

        Public Overridable Overloads Sub setTimeBase(ByVal timeBase As TimeBase)
        Me.f_timeBase = timeBase
        End Sub
    

        Public Overridable Overloads Sub deallocate()
        End Sub
    

        Public Overridable Overloads Sub prefetch()
        End Sub
    

        Public Overridable Overloads Sub realize()
        End Sub
    

        Public Overridable Overloads Sub setLoopCount(ByVal count As Integer)
        Me.f_loopCountP = count
        End Sub
    

        Public Overridable Overloads Function getLoopCount() As Integer
        Return Me.f_loopCountP
        End Function
    

        Public Overridable Overloads Function setMediaTime(ByVal now As Long) As Long
        Return 0
        End Function
    

        Public Overridable Overloads Sub start()
        Me.setState(Player.JStatic.f_STARTED)
        End Sub
    

        Public Overridable Overloads Sub [stop]()
        Me.setState(Player.JStatic.f_PREFETCHED)
        End Sub
    

        Public Overridable Overloads Sub setVolume(ByVal leftVolume As Integer, ByVal rightVolume As Integer)
        End Sub

        Private Sub jimpl_Player_realize_1() Implements Player.realize
            Me.realize()
        End Sub

        Private Sub jimpl_Player_prefetch_2() Implements Player.prefetch
            Me.prefetch()
        End Sub

        Private Sub jimpl_Player_start_3() Implements Player.start
            Me.start()
        End Sub

        Private Sub jimpl_Player_stop_4() Implements Player.[stop]
            Me.[stop]()
        End Sub

        Private Sub jimpl_Player_deallocate_5() Implements Player.deallocate
            Me.deallocate()
        End Sub

        Private Sub jimpl_Player_close_6() Implements Player.close
            Me.close()
        End Sub

        Private Function jimpl_Player_setMediaTime_7(ByVal jp0 As Long) As Long Implements Player.setMediaTime
            Return Me.setMediaTime(jp0)
        End Function

        Private Function jimpl_Player_getMediaTime_8() As Long Implements Player.getMediaTime
            Return Me.getMediaTime()
        End Function

        Private Function jimpl_Player_getState_9() As Integer Implements Player.getState
            Return Me.getState()
        End Function

        Private Function jimpl_Player_getDuration_10() As Long Implements Player.getDuration
            Return Me.getDuration()
        End Function

        Private Function jimpl_Player_getContentType_11() As String Implements Player.getContentType
            Return Me.getContentType()
        End Function

        Private Sub jimpl_Player_setLoopCount_12(ByVal jp0 As Integer) Implements Player.setLoopCount
            Me.setLoopCount(jp0)
        End Sub

        Private Sub jimpl_Player_addPlayerListener_13(ByVal jp0 As PlayerListener) Implements Player.addPlayerListener
            Me.addPlayerListener(jp0)
        End Sub

        Private Sub jimpl_Player_removePlayerListener_14(ByVal jp0 As PlayerListener) Implements Player.removePlayerListener
            Me.removePlayerListener(jp0)
        End Sub

        Private Function jimpl_Player_getTimeBase_15() As TimeBase Implements Player.getTimeBase
            Return Me.getTimeBase()
        End Function

        Private Sub jimpl_Player_setTimeBase_16(ByVal jp0 As TimeBase) Implements Player.setTimeBase
            Me.setTimeBase(jp0)
        End Sub

        Private Function jimpl_TimeBaseInterface_getTimeBase_1() As TimeBase Implements TimeBaseInterface.getTimeBase
            Return Me.getTimeBase()
        End Function

        Private Sub jimpl_TimeBaseInterface_setTimeBase_2(ByVal jp0 As TimeBase) Implements TimeBaseInterface.setTimeBase
            Me.setTimeBase(jp0)
        End Sub

        Private Sub jimpl_Controllable2_setVolume_1(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements Controllable2.setVolume
            Me.setVolume(jp0, jp1)
        End Sub

        Private Function jimpl_Controllable_getControls_1() As Control() Implements Controllable.getControls
            Return Me.getControls()
        End Function

        Private Function jimpl_Controllable_getControl_2(ByVal jp0 As String) As Control Implements Controllable.getControl
            Return Me.getControl(jp0)
        End Function
    End Class

End Namespace

