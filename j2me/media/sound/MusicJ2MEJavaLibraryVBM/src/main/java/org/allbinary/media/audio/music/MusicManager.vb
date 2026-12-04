' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class MusicManager
        Public f_commonStrings As CommonStrings
        Public f_commonSeps As CommonSeps
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper
        Public f_playerStateUtil As PlayerStateUtil
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_playerListener As PlayerListener
        Public f_PLAY As String
        Public f_SONG As String
        Public f_NEXT_SONG As String
        Public f_STOPPING As String
        Public f_ENDING As String
        Public f_WAITING_FOR_MEDIA_TO_END As String
        Public f_ALREADY_PLAYING As String
        Public f_ALREADY_ENDED As String
        Public f_songList As BasicArrayList
        Public f_currentSongSound As Sound
        Public f_nextSongSound As Sound
        Public f_reset As Boolean
        Public f_noDuration As Boolean
        Public f_stopped As Boolean

        Private Sub jfields_MusicManager()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonSeps = CommonSeps.getInstance()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
            Me.f_playerStateUtil = PlayerStateUtil.getInstance()
            Me.f_timeDelayHelper = New TimeDelayHelper(0)
            Me.f_playerListener = New MusicManagerPlayerListener(Me)
            Me.f_PLAY = "Play "
            Me.f_SONG = " for: "
            Me.f_NEXT_SONG = JR.str(CommonLabels.getInstance().f_NEXT) & " Song: "
            Me.f_STOPPING = "Stopping Current Song: "
            Me.f_ENDING = "Ending Current Song: "
            Me.f_WAITING_FOR_MEDIA_TO_END = "Waiting for media to end"
            Me.f_ALREADY_PLAYING = "Already Playing: "
            Me.f_ALREADY_ENDED = "Last Song already ended: "
            Me.f_currentSongSound = NoSound.getInstance()
            Me.f_nextSongSound = NoSound.getInstance()
            Me.f_stopped = True
        End Sub
    

        Public Sub New(ByVal musicServiceClass As String, ByVal songList As BasicArrayList)
            Me.jfields_MusicManager()
        Me.f_songList = songList
        End Sub
    

        Public Overridable Overloads Sub startNewSong()
        If JR.same(Me.f_nextSongSound, NoSound.getInstance()) Then
            Dim randomSongSound As Sound = CType(Me.f_basicArrayListUtil.getRandom(Me.f_songList), Sound)
            Me.nextSong(randomSongSound, 0, 0)
        End If
        Me.process()
        End Sub
    

        Public Overridable Overloads Sub nextSong(ByVal nextSongSound As Sound, ByVal leftVolume As Integer, ByVal rightVolume As Integer)
        PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_NEXT_SONG).append(nextSongSound.getResource())), Me, Me.f_commonStrings.f_PROCESS)
        Me.f_nextSongSound = nextSongSound
        Me.reset()
        Me.f_stopped = False
        End Sub
    

        Public Overridable Overloads Sub reset()
        Me.f_reset = True
        End Sub
    

        Public Overridable Overloads Sub process()
        Try
            If Me.f_stopped Then
                Return
            End If
            If Me.f_songList.size() = 0 Then
                Return
            End If
            If (Me.f_timeDelayHelper.isTime(Me.f_gameTickTimeDelayHelper.f_startTime) AndAlso (Not (Me.f_noDuration))) OrElse Me.f_reset Then
                Me.f_reset = False
                Me.f_noDuration = False
                Dim endingCurrentSongSound As Sound = Me.f_currentSongSound
                Dim nextSongSound As Sound = Me.f_nextSongSound
                Me.f_nextSongSound = NoSound.getInstance()
                If JR.same(nextSongSound, NoSound.getInstance()) Then
                    Me.f_currentSongSound = CType(BasicArrayListUtil.getInstance().getRandom(Me.f_songList), Sound)
                Else
                    Me.f_currentSongSound = nextSongSound
                End If
                Dim startingCurrentSongSound As Sound = Me.f_currentSongSound
                Dim duration As Long = CLng(Me.f_currentSongSound.getDuration())
                Me.f_timeDelayHelper.f_delay = CInt(duration)
                If duration <= 0 Then
                    Dim NO_DURATION_FOR As String = "No Duration for: "
                    PreLogUtil.put(JR.toString(New StringMaker().append(NO_DURATION_FOR).append(Me.f_currentSongSound.getResource())), Me, Me.f_commonStrings.f_PROCESS)
                    Me.f_currentSongSound.getPlayerP().addPlayerListener(Me.f_playerListener)
                    Me.f_noDuration = True
                End If
                If Not JR.same(endingCurrentSongSound, NoSound.getInstance()) Then
                    If (JR.same(endingCurrentSongSound, startingCurrentSongSound)) AndAlso (endingCurrentSongSound.getPlayerP().getState() = Player.JStatic.f_STARTED) Then
                        PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_ALREADY_PLAYING).append(endingCurrentSongSound.getResource())), Me, Me.f_commonStrings.f_PROCESS)
                        PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_STOPPING).append(endingCurrentSongSound.getResource()).append(Me.f_SONG).appendlong(duration)), Me, Me.f_commonStrings.f_PROCESS)
                        endingCurrentSongSound.getPlayerP().[stop]()
                        Me.waitForStateChange(endingCurrentSongSound, startingCurrentSongSound)
                    Else
                        If endingCurrentSongSound.getPlayerP().getState() = Player.JStatic.f_STARTED Then
                            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_STOPPING).append(endingCurrentSongSound.getResource()).append(Me.f_SONG).appendlong(duration)), Me, Me.f_commonStrings.f_PROCESS)
                            endingCurrentSongSound.getPlayerP().[stop]()
                            Me.waitForStateChange(endingCurrentSongSound, startingCurrentSongSound)
                        Else
                            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_ALREADY_ENDED).append(Me.f_PLAY).append(startingCurrentSongSound.getResource())), Me, Me.f_commonStrings.f_PROCESS)
                            If AvianUtil.isAvian() Then
                                endingCurrentSongSound.getPlayerP().[stop]()
                                startingCurrentSongSound.getPlayerP().[stop]()
                            End If
                            startingCurrentSongSound.getPlayerP().start()
                        End If
                    End If
                Else
                    PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_PLAY).append(Me.f_currentSongSound.getResource()).append(Me.f_SONG).appendlong(duration)), Me, Me.f_commonStrings.f_PROCESS)
                    Me.f_currentSongSound.getPlayerP().start()
                End If
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim resource As String = StringUtil.getInstance().f_EMPTY_STRING
            If Not JR.same(Me.f_currentSongSound, NoSound.getInstance()) Then
                resource = Me.f_currentSongSound.getResource()
            End If
            PreLogUtil.putOE(JR.str(Me.f_commonStrings.f_EXCEPTION_LABEL) & JR.str(resource), Me, Me.f_commonStrings.f_PROCESS, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub waitForStateChange(ByVal endingCurrentSongSound As Sound, ByVal startingCurrentSongSound As Sound)
        Do While endingCurrentSongSound.getPlayerP().getState() = Player.JStatic.f_STARTED
            PreLogUtil.put(Me.f_WAITING_FOR_MEDIA_TO_END, Me, Me.f_commonStrings.f_PROCESS)
            Thread.sleep(100)
        jcontinue1:
        Loop
        jbreak1:
        PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_playerStateUtil.convert(endingCurrentSongSound.getPlayerP().getState())).append(Me.f_commonSeps.f_SPACE).append(Me.f_PLAY).append(startingCurrentSongSound.getResource())), Me, Me.f_commonStrings.f_PROCESS)
        startingCurrentSongSound.getPlayerP().start()
        End Sub
    

        Public Overridable Overloads Sub [stop]()
        Try
            Dim currentSongSound As Sound = Me.f_currentSongSound
            If Not JR.same(currentSongSound, NoSound.getInstance()) Then
                Me.f_stopped = True
                PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_ENDING).append(currentSongSound.getResource())), Me, Me.f_commonStrings.f_PROCESS)
                currentSongSound.getPlayerP().[stop]()
            End If
            Me.f_timeDelayHelper.setStartTime(0)
            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_commonStrings.f_END).append(StringUtil.getInstance().toString(currentSongSound))), Me, Me.f_commonStrings.f_END)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim resource As String = StringUtil.getInstance().f_EMPTY_STRING
            If Not JR.same(currentSongSound, NoSound.getInstance()) Then
                resource = currentSongSound.getResource()
            End If
            PreLogUtil.putOE(JR.str(Me.f_commonStrings.f_EXCEPTION_LABEL) & JR.str(resource), Me, Me.f_commonStrings.f_END, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

    Public Class MusicManagerPlayerListener
        Implements PlayerListener
        Public f_musicManager As MusicManager
        

        Public Sub New(ByVal musicManager_ As MusicManager)
            Me.f_musicManager = musicManager_
        End Sub
        

        Public Overridable Overloads Sub playerUpdate(ByVal player_ As Player, ByVal [event] As String, ByVal eventData As Object)
            PreLogUtil.put([event], Me, Me.f_musicManager.f_commonStrings.f_PROCESS)
            If ((JR.sameString([event], PlayerListener.JStatic.f_END_OF_MEDIA)) OrElse (JR.sameString([event], PlayerListener.JStatic.f_STOPPED))) OrElse (JR.same([event], PlayerListener.JStatic.f_CLOSED)) Then
                Me.f_musicManager.reset()
            End If
        End Sub

        Private Sub jimpl_PlayerListener_playerUpdate_1(ByVal jp0 As Player, ByVal jp1 As String, ByVal jp2 As Object) Implements PlayerListener.playerUpdate
            Me.playerUpdate(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

