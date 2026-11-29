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

    Public Class PlayerComposite
        Implements Controllable, Player
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_player As Player
        Public f_timeElapsedHelper As TimeDelayHelper
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper

        Private Sub jfields_PlayerComposite()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_timeElapsedHelper = New TimeDelayHelper(0)
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal player As Player, ByVal repeatTime As Integer)
            Me.jfields_PlayerComposite()
        Me.f_player = player
        Me.f_timeElapsedHelper.f_delay = repeatTime
        End Sub
    

        Public Overridable Overloads Sub addPlayerListener(ByVal playerListener As PlayerListener)
        Me.f_player.addPlayerListener(playerListener)
        End Sub
    

        Public Overridable Overloads Sub removePlayerListener(ByVal playerListener As PlayerListener)
        Me.f_player.removePlayerListener(playerListener)
        End Sub
    

        Public Overridable Overloads Sub close()
        Me.f_player.close()
        End Sub
    

        Public Overridable Overloads Sub deallocate()
        Me.f_player.deallocate()
        End Sub
    

        Public Overridable Overloads Function getContentType() As String
        Return Me.f_player.getContentType()
        End Function
    

        Public Overridable Overloads Function getDuration() As Long
        Return Me.f_player.getDuration()
        End Function
    

        Public Overridable Overloads Function getMediaTime() As Long
        Return Me.f_player.getMediaTime()
        End Function
    

        Public Overridable Overloads Function getTimeBase() As TimeBase
        Return (CType(Me.f_player, TimeBaseInterface)).getTimeBase()
        End Function
    

        Public Overridable Overloads Sub setTimeBase(ByVal timeBase As TimeBase)
        Call (CType(Me.f_player, TimeBaseInterface)).setTimeBase(timeBase)
        End Sub
    

        Public Overridable Overloads Sub prefetch()
        Try
            Me.f_player.prefetch()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "prefetch", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub realize()
        Try
            Me.f_player.realize()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "realize", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getState() As Integer
        Return Me.f_player.getState()
        End Function
    

        Public Overridable Overloads Sub setLoopCount(ByVal count As Integer)
        Me.f_player.setLoopCount(count)
        End Sub
    

        Public Overridable Overloads Function setMediaTime(ByVal now As Long) As Long
        Try
            Return Me.f_player.setMediaTime(now)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setMediaTime", e)
            Return -1
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub start()
        Try
            If Me.f_timeElapsedHelper.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) Then
                Me.f_player.start()
            End If
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_START_METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub [stop]()
        Try
            Me.f_player.[stop]()
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "stop", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getControl(ByVal controlType As String) As Control
        Return Me.f_player.getControl(controlType)
        End Function
    

        Public Overridable Overloads Function getControls() As Control()
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Sub setVolume(ByVal leftVolume As Integer, ByVal rightVolume As Integer)
        Dim controllable2 As Controllable2 = (CType(Me.f_player, Controllable2))
        controllable2.setVolume(leftVolume, rightVolume)
        End Sub
    

        Public Overridable Overloads Function getPlayerP() As Player
        Return Me.f_player
        End Function

        Private Function jimpl_Controllable_getControls_1() As Control() Implements Controllable.getControls
            Return Me.getControls()
        End Function

        Private Function jimpl_Controllable_getControl_2(ByVal jp0 As String) As Control Implements Controllable.getControl
            Return Me.getControl(jp0)
        End Function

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
    End Class

End Namespace

