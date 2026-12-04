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

    Public Class AndroidMediaPlayerWrapper
        Inherits BasicPlayer
        Public f_logUtil As LogUtil
        Public f_mediaPlayer As MediaPlayer
        Public Shared f_NULL_ANDROID_MEDIA_PLAYER_WRAPPER As AndroidMediaPlayerWrapper

        Shared Sub New()
            AndroidMediaPlayerWrapper.f_NULL_ANDROID_MEDIA_PLAYER_WRAPPER = AndroidMediaPlayerWrapper.createPlayerWrapper()
        End Sub

        Private Sub jfields_AndroidMediaPlayerWrapper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_mediaPlayer = NullAndroidCanvas.f_NULL_MEDIA_PLAYER
        End Sub
    

        Public Shared Overloads Function createPlayerWrapper() As AndroidMediaPlayerWrapper
        Try
            Return New AndroidMediaPlayerWrapper(StringUtil.getInstance().f_EMPTY_STRING)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(New JRuntimeException())
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Sub New(ByVal resource As String)
            Me.jfields_AndroidMediaPlayerWrapper()
        Try
            If JR.sameString(resource, StringUtil.getInstance().f_EMPTY_STRING) Then
            Else
                Dim resourceUtil_ As ResourceUtil = ResourceUtil.getInstance()
                Dim mediaPlayer As MediaPlayer = MediaPlayer.create(resourceUtil_.getContext(), resourceUtil_.getResourceId(resource).intValue())
                If mediaPlayer Is Nothing Then
                    Throw JR.toThrow(New JException(JR.toString(New StringMaker().append("Failed to create media player for: ").append(resource).append(" with id: ").append(JR.toString(resourceUtil_.getResourceId(resource))))))
                End If
                Me.setMediaPlayer(mediaPlayer)
                Me.f_mediaPlayer.setLooping(False)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(JR.str(Me.f_commonStrings.f_EXCEPTION_LABEL) & JR.str(resource), Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub setLoopCount(ByVal count As Integer)
        MyBase.setLoopCount(count)
        If (Not JR.same(Me.f_mediaPlayer, NullAndroidCanvas.f_NULL_MEDIA_PLAYER)) AndAlso (Me.f_mediaPlayer IsNot Nothing) Then
            If count = 0 Then
                Me.f_mediaPlayer.setLooping(False)
            Else
            End If
        End If
        End Sub
    

        Public Overloads Overrides Sub addPlayerListener(ByVal playerListener_ As PlayerListener)
        MyBase.addPlayerListener(playerListener_)
        End Sub
    

        Public Overloads Overrides Sub removePlayerListener(ByVal playerListener_ As PlayerListener)
        MyBase.removePlayerListener(playerListener_)
        End Sub
    

        Public Overloads Overrides Function getState() As Integer
        If Me.f_mediaPlayer.isPlaying() Then
            Return Player.JStatic.f_STARTED
        Else
            Return Player.JStatic.f_PREFETCHED
        End If
        End Function
    

        Public Overloads Overrides Sub close()
        Try
            Me.f_mediaPlayer.release()
            Me.f_mediaPlayer = NullAndroidCanvas.f_NULL_MEDIA_PLAYER
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CLOSE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub start()
        Try
            If Me.f_mediaPlayer.isPlaying() Then
                Me.f_mediaPlayer.pause()
                Me.f_mediaPlayer.seekTo(0)
            End If
            Me.f_mediaPlayer.start()
            MyBase.start()
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_START_METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub [stop]()
        Try
            Me.f_mediaPlayer.[stop]()
            Me.f_mediaPlayer.prepare()
            MyBase.[stop]()
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "stop", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub update(ByVal [event] As String)
        Me.f_logUtil.putF("LineEvent: " & JR.str([event]), Me, Me.f_commonStrings.f_UPDATE)
        Dim size As Integer = Me.f_listenersList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim listener As PlayerListener = CType(Me.f_listenersList.f_objectArray(index), PlayerListener)
            listener.playerUpdate(Me, [event], NullUtil.getInstance().f_NULL_OBJECT)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Sub setVolume(ByVal leftVolume As Integer, ByVal rightVolume As Integer)
        Me.f_mediaPlayer.setVolume((CSng(leftVolume)) / 100.0F, (CSng(rightVolume)) / 100.0F)
        End Sub
    

        Public Overloads Overrides Function getDuration() As Long
        Return CLng(Me.f_mediaPlayer.getDuration())
        End Function
    

        Public Overridable Overloads Sub setMediaPlayer(ByVal mediaPlayer As MediaPlayer)
        Me.f_mediaPlayer = mediaPlayer
        End Sub
    

        Public Overridable Overloads Function getMediaPlayer() As MediaPlayer
        Return Me.f_mediaPlayer
        End Function
    End Class

End Namespace

