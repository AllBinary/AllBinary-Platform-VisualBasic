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

    Public Class RemoteHighScoresProcessor
        Implements RemoteHighScoresProcessorInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_noCrypt As NoCrypt

        Private Sub jfields_RemoteHighScoresProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_noCrypt = New NoCrypt()
        End Sub
    

        Public Sub New()
            Me.jfields_RemoteHighScoresProcessor()
        End Sub
    

        Public Overridable Overloads Sub process(ByVal remoteHighScores_ As RemoteHighScores, ByVal abeClientInformation As AbeClientInformationInterface, ByVal gameInfo_ As GameInfo)
        Me.f_logUtil.putF("Begin Remote HighScores Retrieval", Me, Me.f_commonStrings.f_PROCESS)
        Dim gameInfoData_ As GameInfoData = GameInfoData.getInstance()
        Dim hashtable_ As ABHashtable = abeClientInformation.toHashtable()
        HashtableUtil.getInstance().putAll(gameInfo_.toHashtable(), hashtable_)
        hashtable_.put(gameInfoData_.f_SOFTWARE_INFORMATION, JR.toString(remoteHighScores_.getSoftwareInformation()))
        hashtable_.put(remoteHighScores_.f_ASCENDING_u9, JR.toString(remoteHighScores_.getAscending()))
        Dim displayInfoSingleton_ As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        hashtable_.put(displayInfoSingleton_.f_ORIENTATION, BooleanFactory.getInstance().toStringb(displayInfoSingleton_.isPortrait()))
        hashtable_.put(RemoteHighScoresData.getInstance().f_GAME_CONFIGURATION, JR.toString(GameConfigurationCentral.getInstance()))
        If XmlRpcAbeClient.f_isOnline Then
            Dim resultHashtable As ABHashtable = CType(New XmlRpcRemoteHighScoresClient(abeClientInformation, "highscoresservicessl.php", "HighScoresService.process").[get](hashtable_, Me.f_noCrypt), ABHashtable)
            remoteHighScores_.update(resultHashtable)
        End If
        End Sub

        Private Sub jimpl_RemoteHighScoresProcessorInterface_process_1(ByVal jp0 As RemoteHighScores, ByVal jp1 As AbeClientInformationInterface, ByVal jp2 As GameInfo) Implements RemoteHighScoresProcessorInterface.process
            Me.process(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

