' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class BasicHighScoresFactory
        Inherits HighScoresBase
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_highScoresArray As HighScores()
        Public f_TOP As String
        Public f_SCORES As String
        Public f_PERSONAL_HIGH_SCORES As String
        Public f_FETCH As String

        Private Sub jfields_BasicHighScoresFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_highScoresArray = New HighScores((1) - 1) {}
            Me.f_TOP = "Top"
            Me.f_SCORES = "Scores"
            Me.f_PERSONAL_HIGH_SCORES = "Personal Top Scores"
            Me.f_FETCH = "fetchHighScores"
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal softwareInformation_ As SoftwareInformation)
            Me.jfields_BasicHighScoresFactory()
        Me.f_abeClientInformation = abeClientInformation
        End Sub
    

        Public Overloads Overrides Sub fetchHighScores(ByVal gameInfo_ As GameInfo, ByVal highScoresResultsListener_ As HighScoresResultsListener)
        Me.f_logUtil.putF("Getting Local HighScores", Me, Me.f_FETCH)
        Me.fetchHighScoresPreload(gameInfo_, highScoresResultsListener_, True)
        End Sub
    

        Public Overloads Overrides Sub fetchHighScoresPreload(ByVal gameInfo_ As GameInfo, ByVal highScoresResultsListener_ As HighScoresResultsListener, ByVal preload As Boolean)
        Try
            Me.f_highScoresArray(0) = RecordStoreHighScores.getInstance(Me.f_abeClientInformation, gameInfo_, Me.f_TOP, Me.f_PERSONAL_HIGH_SCORES, Me.f_SCORES, New ScoreComparator(True))
            highScoresResultsListener_.setHighScoresArray(Me.f_highScoresArray)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_FETCH, e)
            Else
                Throw
            End If
        End Try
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

End Namespace

