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

    Public Class BasicHighScoresFactory
        Inherits HighScoresBase
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_softwareInformation As SoftwareInformation
        Public f_highScoresArray As HighScores()
        Public f_TOP As String
        Public f_SCORES As String
        Public f_PERSONAL_HIGH_SCORES As String
        Public f_WORLD_TOP_SCORES As String
        Public f_FETCH As String

        Private Sub jfields_BasicHighScoresFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_highScoresArray = New HighScores((2) - 1) {}
            Me.f_TOP = "Top"
            Me.f_SCORES = "Scores"
            Me.f_PERSONAL_HIGH_SCORES = "Personal Top Scores"
            Me.f_WORLD_TOP_SCORES = "World Top Scores"
            Me.f_FETCH = "fetchHighScores"
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal softwareInformation_ As SoftwareInformation)
            Me.jfields_BasicHighScoresFactory()
        Me.f_abeClientInformation = abeClientInformation
        Me.f_softwareInformation = softwareInformation_
        End Sub
    

        Public Overloads Overrides Sub fetchHighScores(ByVal gameInfo_ As GameInfo, ByVal highScoresResultsListener_ As HighScoresResultsListener)
        Me.f_logUtil.putF("Getting Remote/Local HighScores", Me, Me.f_FETCH)
        Me.fetchHighScoresPreload(gameInfo_, highScoresResultsListener_, True)
        End Sub
    

        Public Overloads Overrides Sub fetchHighScoresPreload(ByVal gameInfo_ As GameInfo, ByVal highScoresResultsListener_ As HighScoresResultsListener, ByVal preload As Boolean)
        SecondaryThreadPool.getInstance().runTask(New BasicHighScoresFactory_jAnon1(Me, gameInfo_, preload, highScoresResultsListener_))
        End Sub
    

        Public Overloads Overrides Function createHighScoresHelper() As HighScoresHelperBaseInterface
        Return New HighScoresHelper2()
        End Function
    

        Public Shared Overloads Function loaded(ByVal index2 As Integer) As Boolean
        If index2 >= 0 Then
            Return True
        End If
        Return False
        End Function
    End Class

    Public Class BasicHighScoresFactory_jAnon1
        Inherits ARunnable
        Public jouter As BasicHighScoresFactory
        Public jc_gameInfo As GameInfo
        Public jc_preload As Boolean
        Public jc_highScoresResultsListener As HighScoresResultsListener

        Public Sub New(ByVal jouter As BasicHighScoresFactory, ByVal jc_gameInfo As GameInfo, ByVal jc_preload As Boolean, ByVal jc_highScoresResultsListener As HighScoresResultsListener)
            MyBase.New()
            Me.jouter = jouter
            Me.jc_gameInfo = jc_gameInfo
            Me.jc_preload = jc_preload
            Me.jc_highScoresResultsListener = jc_highScoresResultsListener
        End Sub

        Public Overloads Overrides Sub run()
                Dim logUtil_ As LogUtil = LogUtil.getInstance()
                Try
                    logUtil_.putF(Me.jouter.f_commonStrings.f_START, Me, Me.jouter.f_FETCH)
                    Me.jouter.f_highScoresArray(0) = RecordStoreHighScores.getInstance(Me.jouter.f_abeClientInformation, Me.jc_gameInfo, Me.jouter.f_TOP, Me.jouter.f_PERSONAL_HIGH_SCORES, Me.jouter.f_SCORES, New ScoreComparator(True))
                    Dim gameType_ As GameType = Me.jc_gameInfo.getGameType()
                    Dim gameTypeFactory_ As GameTypeFactory = GameTypeFactory.getInstance()
                    Dim gameInfo2 As GameInfo = Me.jc_gameInfo
                    If (JR.same(gameType_, gameTypeFactory_.f_SINGLE_PLAYER)) OrElse (JR.same(gameType_, gameTypeFactory_.f_BOT)) Then
                        gameInfo2 = BasicHighScoresGameInfoFactory.getInstance().f_SINGLE_PLAYER_SERVER
                    ElseIf JR.same(gameType_, gameTypeFactory_.f_MULTI_PLAYER) Then
                        gameInfo2 = BasicHighScoresGameInfoFactory.getInstance().f_MULTI_PLAYER_SERVER
                    End If
                    Me.jouter.f_highScoresArray(1) = RemoteHighScores.getInstancePreload(Me.jouter.f_abeClientInformation, Me.jouter.f_softwareInformation, gameInfo2, Me.jouter.f_WORLD_TOP_SCORES, Me.jouter.f_SCORES, BooleanFactory.getInstance().f_FALSE, Me.jc_preload)
                    logUtil_.putF(Me.jouter.f_commonStrings.f_END, Me, Me.jouter.f_FETCH)
                    LastFetchHighScoresFactory.getInstance().f_highScoresArray = Me.jouter.f_highScoresArray
                    Me.jc_highScoresResultsListener.setHighScoresArray(Me.jouter.f_highScoresArray)
                Catch jex1 As System.Exception
                    Dim jt1 As Object = JR.throwable(jex1)
                    If TypeOf jt1 Is JException Then
                        Dim e As JException = jt1
                    logUtil_.put(Me.jouter.f_commonStrings.f_EXCEPTION, Me, Me.jouter.f_FETCH, e)
                    Else
                        Throw
                    End If
                End Try
        End Sub
    End Class

End Namespace

