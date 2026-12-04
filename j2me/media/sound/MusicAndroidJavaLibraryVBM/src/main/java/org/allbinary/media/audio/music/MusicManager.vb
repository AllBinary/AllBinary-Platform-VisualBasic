' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class MusicManager
        Public f_PLAY As String
        Public f_FOR As String
        Public f_commonStrings As CommonStrings
        Public f_musicStrings As MusicStrings
        Public f_commonStateStrings As CommonStateStrings
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public f_resourceUtil As ResourceUtil
        Public f_androidServicesUtil As AndroidServicesUtil
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_timeDelayHelper2 As TimeDelayHelper
        Public f_songList As BasicArrayList
        Public f_currentSongSound As Sound
        Public f_nextSongSound As Sound
        Public f_leftVolume As Integer
        Public f_rightVolume As Integer
        Public f_musicServiceClass As String
        Public f_currentIntent As Intent

        Private Sub jfields_MusicManager()
            Me.f_PLAY = "Play "
            Me.f_FOR = " for: "
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_musicStrings = MusicStrings.getInstance()
            Me.f_commonStateStrings = CommonStateStrings.getInstance()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
            Me.f_resourceUtil = ResourceUtil.getInstance()
            Me.f_androidServicesUtil = AndroidServicesUtil.getInstance()
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
            Me.f_timeDelayHelper = New TimeDelayHelper(0)
            Me.f_timeDelayHelper2 = New TimeDelayHelper(1200)
            Me.f_currentSongSound = NoSound.getInstance()
            Me.f_nextSongSound = NoSound.getInstance()
            Me.f_leftVolume = 100
            Me.f_rightVolume = 100
        End Sub
    

        Public Sub New(ByVal musicServiceClass As String, ByVal songList As BasicArrayList)
            Me.jfields_MusicManager()
        PreLogUtil.put(JR.str(Me.f_commonStateStrings.f_CONTEXT) & JR.str(Me.f_resourceUtil.getContext()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.f_musicServiceClass = musicServiceClass
        Me.f_currentIntent = New Intent(Me.f_resourceUtil.getContext(), musicServiceClass)
        Me.f_songList = songList
        End Sub
    

        Public Overridable Overloads Sub nextSong(ByVal nextSongSound As Sound, ByVal leftVolume As Integer, ByVal rightVolume As Integer)
        If nextSongSound Is Nothing Then
            nextSongSound = NoSound.getInstance()
        End If
        Me.f_nextSongSound = nextSongSound
        Me.f_leftVolume = leftVolume
        Me.f_rightVolume = rightVolume
        Me.reset()
        End Sub
    

        Public Overridable Overloads Sub reset()
        Me.f_timeDelayHelper.f_delay = 0
        End Sub
    

        Public Overridable Overloads Sub process()
        If Me.f_songList.size() = 0 Then
            Return
        End If
        If Me.f_timeDelayHelper.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) Then
            Me.startNewSong()
            Return
        End If
        If Me.f_timeDelayHelper2.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) Then
            If Me.f_androidServicesUtil.isServiceRunning(Me.f_musicServiceClass) Then
            Else
                Me.startNewSong()
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub show()
        If True Then
        Dim index As Integer = Me.f_songList.size()
        Do While (JR.preDec(index)) >= 0
            Dim sound_ As Sound = CType(Me.f_songList.[get](index), Sound)
            Dim duration As Long = CLng(sound_.getDuration())
            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_PLAY).append(sound_.getResource()).append(Me.f_FOR).appendlong(duration)), Me, Me.f_commonStrings.f_PROCESS)
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub startNewSong()
        Try
            Me.f_resourceUtil.getContext().stopService(Me.f_currentIntent)
            If JR.same(Me.f_nextSongSound, NoSound.getInstance()) Then
                Me.f_currentSongSound = CType(Me.f_basicArrayListUtil.getRandom(Me.f_songList), Sound)
            Else
                Me.f_currentSongSound = Me.f_nextSongSound
                Me.f_nextSongSound = NoSound.getInstance()
            End If
            Dim duration As Long = CLng(Me.f_currentSongSound.getDuration())
            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_PLAY).append(Me.f_currentSongSound.getResource()).append(Me.f_FOR).appendlong(duration)), Me, Me.f_commonStrings.f_PROCESS)
            Me.f_timeDelayHelper.f_delay = CInt(duration)
            Me.f_currentIntent.putExtra(Me.f_musicStrings.f_SONG_EXTRA, Me.f_resourceUtil.getResourceId(Me.f_currentSongSound.getResource()).intValue())
            Me.f_currentIntent.putExtra(Me.f_musicStrings.f_LEFT_VOLUME, Me.f_leftVolume)
            Me.f_currentIntent.putExtra(Me.f_musicStrings.f_RIGHT_VOLUME, Me.f_rightVolume)
            Me.f_resourceUtil.getContext().startService(Me.f_currentIntent)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim resource As String = StringUtil.getInstance().f_EMPTY_STRING
            If Me.f_currentSongSound IsNot Nothing Then
                resource = Me.f_currentSongSound.getResource()
            End If
            PreLogUtil.putOE(JR.str(Me.f_commonStrings.f_EXCEPTION_LABEL) & JR.str(resource), Me, Me.f_commonStrings.f_PROCESS, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub [stop]()
        Me.f_resourceUtil.getContext().stopService(Me.f_currentIntent)
        End Sub
    

        Public Shared Overloads Sub pause(ByVal activity As Activity, ByVal musicServiceClass As String)
        Dim commonStateStrings_ As CommonStateStrings = CommonStateStrings.getInstance()
        Dim musicPauseIntent As Intent = New Intent(CType(activity, Context), musicServiceClass)
        musicPauseIntent.putExtra(commonStateStrings_.f_ON_START_COMMAND, 1)
        activity.startService(musicPauseIntent)
        End Sub
    

        Public Shared Overloads Sub [resume](ByVal activity As Activity, ByVal musicServiceClass As String)
        If AndroidServicesUtil.getInstance().isServiceRunning(musicServiceClass) Then
            Dim commonStateStrings_ As CommonStateStrings = CommonStateStrings.getInstance()
            Dim musicResumeIntent As Intent = New Intent(activity, musicServiceClass)
            musicResumeIntent.putExtra(commonStateStrings_.f_ON_START_COMMAND, 2)
            activity.startService(musicResumeIntent)
        End If
        End Sub
    End Class

End Namespace

