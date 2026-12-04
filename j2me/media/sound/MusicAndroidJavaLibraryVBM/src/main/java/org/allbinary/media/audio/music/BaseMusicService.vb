' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class BaseMusicService
        Inherits Service
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_commonStateStrings As CommonStateStrings
        Public f_ALREADY_PLAYING As String
        Public f_WAITING_FOR_MUSIC_TO_END As String
        Public f_player As MediaPlayer
        Public f_songId As Integer
        Public f_leftVolume As Integer
        Public f_rightVolume As Integer

        Public Sub New()
            Me.jfields_BaseMusicService()
        End Sub

        Private Sub jfields_BaseMusicService()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonStateStrings = CommonStateStrings.getInstance()
            Me.f_ALREADY_PLAYING = "This is one song per music service"
            Me.f_WAITING_FOR_MUSIC_TO_END = "Waiting for music to end"
            Me.f_player = NullAndroidCanvas.f_NULL_MEDIA_PLAYER
            Me.f_songId = -1
            Me.f_leftVolume = -1
            Me.f_rightVolume = -1
        End Sub
    

        Public Overloads Overrides Function onBind(ByVal intent As Intent) As IBinder
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStateStrings.f_BIND)
        Return Nothing
        End Function
    

        Public Overloads Overrides Sub onCreate()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStateStrings.f_CREATE)
        End Sub
    

        Public Overloads Overrides Sub onDestroy()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStateStrings.f_DESTROY)
        If Not JR.same(Me.f_player, NullAndroidCanvas.f_NULL_MEDIA_PLAYER) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStateStrings.f_PAUSE)
            Me.f_player.[stop]()
            Me.f_player.reset()
            Me.f_player.release()
        End If
        End Sub
    

        Public Overridable Overloads Sub pause()
        If Not JR.same(Me.f_player, NullAndroidCanvas.f_NULL_MEDIA_PLAYER) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStateStrings.f_PAUSE)
            Me.f_player.pause()
        End If
        End Sub
    

        Public Overridable Overloads Sub [resume]()
        If (Not JR.same(Me.f_player, NullAndroidCanvas.f_NULL_MEDIA_PLAYER)) AndAlso (Not (Me.f_player.isPlaying())) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStateStrings.f_RESUME)
            Me.f_player.start()
        End If
        End Sub
    

        Public Overridable Overloads Sub start()
        Me.f_player = MediaPlayer.create(Me, Me.f_songId)
        Me.f_player.setVolume((CSng(Me.f_leftVolume)) / 100.0F, (CSng(Me.f_rightVolume)) / 100.0F)
        Me.f_player.setLooping(False)
        Me.f_player.start()
        End Sub
    

        Public Overloads Overrides Sub onStart(ByVal intent As Intent, ByVal startid As Integer)
        Me.onStartCommandIntent(intent)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStateStrings.f_START)
        End Sub
    

        Public Overloads Overrides Function onStartCommand(ByVal intent As Intent, ByVal flags As Integer, ByVal startId As Integer) As Integer
        Me.onStartCommandIntent(intent)
        Return Service.f_START_STICKY
        End Function
    

        Public Overridable Overloads Sub onStartCommandIntent(ByVal intent As Intent)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStateStrings.f_ON_START_COMMAND)
        Dim musicStrings_ As MusicStrings = MusicStrings.getInstance()
        If intent IsNot Nothing Then
            Dim command As Integer = intent.getIntExtra(Me.f_commonStateStrings.f_ON_START_COMMAND, -1)
            Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_COMMAND_LABEL) & JR.str(command), Me, Me.f_commonStateStrings.f_ON_START_COMMAND)
            If command = 1 Then
                Me.pause()
                Return
            ElseIf command = 2 Then
                Me.[resume]()
                Return
            Else
                Me.f_songId = intent.getIntExtra(musicStrings_.f_SONG_EXTRA, -1)
                Me.f_leftVolume = intent.getIntExtra(musicStrings_.f_LEFT_VOLUME, -1)
                Me.f_rightVolume = intent.getIntExtra(musicStrings_.f_RIGHT_VOLUME, -1)
            End If
        Else
            Throw JR.toThrow(New JRuntimeException("Started service without intent"))
        End If
        If Me.f_songId <> (-1) Then
            JSystem.gc()
            If (Not JR.same(Me.f_player, NullAndroidCanvas.f_NULL_MEDIA_PLAYER)) AndAlso Me.f_player.isPlaying() Then
                Dim player As MediaPlayer = Me.f_player
                Me.f_logUtil.putF(Me.f_ALREADY_PLAYING, Me, Me.f_commonStateStrings.f_ON_START_COMMAND)
                Dim runnable_ As Runnable = New MusicRunnable(Me, player, intent)
                Dim thread_ As Thread = New Thread(runnable_)
                thread_.start()
                Return
            End If
            Me.start()
        End If
        End Sub
    End Class

    Public Class MusicRunnable
        Inherits ARunnable
        Public f_baseMusicService As BaseMusicService
        Public f_player As MediaPlayer
        Public f_intent As Intent
        

        Public Sub New(ByVal baseMusicService_ As BaseMusicService, ByVal player As MediaPlayer, ByVal intent As Intent)
            Me.f_baseMusicService = baseMusicService_
            Me.f_player = player
            Me.f_intent = intent
        End Sub
        

        Public Overloads Overrides Sub run()
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Dim commonStateStrings_ As CommonStateStrings = CommonStateStrings.getInstance()
            Try
                Do While Me.f_player.isPlaying()
                    logUtil_.putF(Me.f_baseMusicService.f_WAITING_FOR_MUSIC_TO_END, Me, commonStateStrings_.f_ON_START_COMMAND)
                    Thread.sleep(1200)
                jcontinue1:
                Loop
                jbreak1:
                Me.f_baseMusicService.onStartCommandIntent(Me.f_intent)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStateStrings_.f_ON_START_COMMAND, e)
                Else
                    Throw
                End If
            End Try
        End Sub
    End Class

End Namespace

