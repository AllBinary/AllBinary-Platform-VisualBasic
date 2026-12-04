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

    Public Class HighScoreUtil
        Implements HighScoresResultsListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_highScoresFactoryInterface As HighScoresFactoryInterface
        Public f_highScoresArray As HighScores()
        Public f_highScore As HighScore
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_gameInfo As GameInfo
        Public f_highScoresHelper As HighScoresHelperBaseInterface
        Public f_firstTime As Boolean
        Public Shared f_SUBMIT_TEXTBOX_COMMAND As Command

        Shared Sub New()
            HighScoreUtil.f_SUBMIT_TEXTBOX_COMMAND = New Command("Submit", StringUtil.getInstance().f_EMPTY_STRING, Command.f_SCREEN, 1)
        End Sub

        Private Sub jfields_HighScoreUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_firstTime = True
        End Sub
    

        Public Sub New(ByVal highScoresFactoryInterface_ As HighScoresFactoryInterface, ByVal highScoresHelper As HighScoresHelperBaseInterface, ByVal abeClientInformation As AbeClientInformationInterface, ByVal gameInfo_ As GameInfo, ByVal cmdListener As CommandListener, ByVal name As String, ByVal highScore_ As HighScore)
            Me.jfields_HighScoreUtil()
        Me.f_highScoresFactoryInterface = highScoresFactoryInterface_
        Me.f_highScoresHelper = highScoresHelper
        Me.f_highScoresArray = Me.f_highScoresHelper.getHighScoresArray()
        Me.f_highScore = highScore_
        Me.f_abeClientInformation = abeClientInformation
        Me.f_gameInfo = gameInfo_
        End Sub
    

        Public Overridable Overloads Sub setHighScoresArray(ByVal highScoresArray As HighScores())
        Me.f_highScoresArray = highScoresArray
        Me.f_firstTime = False
        Me.saveHighScore()
        End Sub
    

        Public Overridable Overloads Sub update(ByVal name As String)
        HighScoreNamePersistanceSingleton.getInstance().save(Me.f_abeClientInformation, Me.f_gameInfo, name)
        Me.f_highScore.setName(name)
        End Sub
    

        Public Overridable Overloads Sub saveHighScore()
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_commonStrings.f_START).append(StringUtil.getInstance().toString(Me.f_highScore))), Me, "saveHighScore")
        Dim size As Integer = Me.f_highScoresArray.Length
        If Me.f_firstTime AndAlso (size = 0) Then
            Me.f_logUtil.putF("Games canvas did not give us any HighScores", Me, "saveHighScore")
            Me.f_highScoresFactoryInterface.fetchHighScores(Me.f_gameInfo, Me)
            Return
        End If
        Dim highScores_ As HighScores = Nothing
        Dim highScoresAsString As String = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            highScores_ = Me.f_highScoresArray(index)
            highScores_.addHighScore(Me.f_highScore)
            highScoresAsString = JR.toString(highScores_)
            Me.f_logUtil.putF(JR.toString(New StringMaker().append("Added/Adding Score: ").append(highScoresAsString)), Me, "saveHighScore")
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_highScoresHelper.setHighScoresArray(Me.f_highScoresArray)
        End Sub
    

        Public Overridable Overloads Sub submit(ByVal myCanvas_ As MyCanvas)
        Dim commandListener_ As CommandListener = myCanvas_.getCustomCommandListener()
        commandListener_.commandAction(HighScoreUtil.f_SUBMIT_TEXTBOX_COMMAND, myCanvas_)
        End Sub

        Private Sub jimpl_HighScoresResultsListener_setHighScoresArray_1(ByVal jp0 As HighScores()) Implements HighScoresResultsListener.setHighScoresArray
            Me.setHighScoresArray(jp0)
        End Sub
    End Class

End Namespace

