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

    Public Class PCClipWavPlayer
        Inherits BasicPlayer
        Implements LineListener
        Public f_logUtil As LogUtil
        Public f_audioInputStream As AudioInputStream
        Public f_clip As Clip

        Private Sub jfields_PCClipWavPlayer()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal inputStream_ As InputStream)
            Me.jfields_PCClipWavPlayer()
        Dim audioInputStream As AudioInputStream = New AudioInputStream(New ByteArrayInputStream(NullUtil.getInstance().f_NULL_BYTE_ARRAY), NullAudioFormat.f_NULL_AUDIO_FORMAT, 0)
        Dim clip As Clip = New NullClip()
        Try
            audioInputStream = AudioSystem.getAudioInputStream(inputStream_)
            clip = Me.create(audioInputStream)
            If clip Is Nothing Then
                Me.f_logUtil.put("Clip was null", Me, Me.f_commonStrings.f_CONSTRUCTOR, New JException())
                Throw JR.toThrow(New JRuntimeException())
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        Me.f_audioInputStream = audioInputStream
        Me.f_clip = clip
        End Sub
    

        Public Overloads Overrides Sub close()
        MusicThreadPool.getInstance().runTask(New PCClipWavPlayer_jAnon1(Me))
        End Sub
    

        Public Overloads Sub close2()
        Me.f_clip.drain()
        Me.f_clip.flush()
        Me.f_clip.close()
        End Sub
    

        Public Overloads Overrides Function getContentType() As String
        Return StringUtil.getInstance().f_EMPTY_STRING
        End Function
    

        Public Overloads Overrides Sub start()
        MusicThreadPool.getInstance().runTask(New PCClipWavPlayer_jAnon2(Me))
        End Sub
    

        Public Overloads Sub start2()
        Me.f_clip.setFramePosition(0)
        Me.f_clip.[loop](Me.getLoopCount())
        Me.f_clip.start()
        MyBase.start()
        End Sub
    

        Public Overloads Function create(ByVal audioInputStream As AudioInputStream) As Clip
        Dim clip As Clip = AudioSystem.getClip()
        clip.addLineListener(Me)
        clip.open(audioInputStream)
        Return clip
        End Function
    

        Public Overloads Overrides Sub [stop]()
        MusicThreadPool.getInstance().runTask(New PCClipWavPlayer_jAnon3(Me))
        End Sub
    

        Public Overloads Sub stop2()
        Me.f_clip.[stop]()
        MyBase.[stop]()
        End Sub
    

        Public Overloads Overrides Function getControl(ByVal controlType As String) As Control
        Return New NullControl()
        End Function
    

        Public Overloads Overrides Function getControls() As Control()
        Return New Control((0) - 1) {}
        End Function
    

        Public Overloads Overrides Sub setVolume(ByVal leftVolume As Integer, ByVal rightVolume As Integer)
        Me.setVolumeF((CSng(leftVolume)) / 100.0F)
        End Sub
    

        Public Overloads Function getVolume() As Single
        Dim masterGainFloatControl As FloatControl = CType(Me.f_clip.getControl(FloatControl.f_Type.f_MASTER_GAIN), FloatControl)
        Return CSng(JMath.pow(10.0F, masterGainFloatControl.getValue() / 20.0F))
        End Function
    

        Public Overloads Sub setVolumeF(ByVal volume As Single)
        If (volume < 0.0F) OrElse (volume > 1.0F) Then
            Throw JR.toThrow(New JIllegalArgumentException("Volume: " & JR.str(volume)))
        End If
        Dim masterGainFloatControl As FloatControl = CType(Me.f_clip.getControl(FloatControl.f_Type.f_MASTER_GAIN), FloatControl)
        masterGainFloatControl.setValue(20.0F * (CSng(JMath.log10(volume))))
        End Sub
    

        Public Overloads Overrides Function getDuration() As Long
        Return Me.f_clip.getMicrosecondLength() \ 1000
        End Function
    

        Public Overridable Overloads Sub update(ByVal [event] As LineEvent)
        If JR.equals([event].[getType](), LineEvent.f_Type.f_STOP) Then
            Dim size As Integer = Me.f_listenersList.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim listener As PlayerListener = CType(Me.f_listenersList.[get](size), PlayerListener)
                listener.playerUpdate(Me, PlayerListener.JStatic.f_END_OF_MEDIA, Nothing)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        End Sub
    End Class

    Public Class PCClipWavPlayer_jAnon1
        Inherits ARunnable
        Public jouter As PCClipWavPlayer

        Public Sub New(ByVal jouter As PCClipWavPlayer)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
                Try
                    Me.jouter.close2()
                Catch jex2 As System.Exception
                    Dim jt2 As Object = JR.throwable(jex2)
                    If TypeOf jt2 Is JException Then
                        Dim e As JException = jt2
                    PreLogUtil.putOE(Me.jouter.f_commonStrings.f_EXCEPTION, Me, Me.jouter.f_commonStrings.f_PROCESS, e)
                    Else
                        Throw
                    End If
                End Try
        End Sub
    End Class

    Public Class PCClipWavPlayer_jAnon2
        Inherits ARunnable
        Public jouter As PCClipWavPlayer

        Public Sub New(ByVal jouter As PCClipWavPlayer)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
                Try
                    Me.jouter.start2()
                Catch jex3 As System.Exception
                    Dim jt3 As Object = JR.throwable(jex3)
                    If TypeOf jt3 Is JException Then
                        Dim e As JException = jt3
                    PreLogUtil.putOE(Me.jouter.f_commonStrings.f_EXCEPTION, Me, Me.jouter.f_commonStrings.f_PROCESS, e)
                    Else
                        Throw
                    End If
                End Try
        End Sub
    End Class

    Public Class PCClipWavPlayer_jAnon3
        Inherits ARunnable
        Public jouter As PCClipWavPlayer

        Public Sub New(ByVal jouter As PCClipWavPlayer)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Overrides Sub run()
                Try
                    Me.jouter.stop2()
                Catch jex4 As System.Exception
                    Dim jt4 As Object = JR.throwable(jex4)
                    If TypeOf jt4 Is JException Then
                        Dim e As JException = jt4
                    PreLogUtil.putOE(Me.jouter.f_commonStrings.f_EXCEPTION, Me, Me.jouter.f_commonStrings.f_PROCESS, e)
                    Else
                        Throw
                    End If
                End Try
        End Sub
    End Class

End Namespace

