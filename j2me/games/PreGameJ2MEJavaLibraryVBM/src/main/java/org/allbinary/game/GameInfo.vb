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

    Public Class GameInfo
        Public f_logUtil As LogUtil
        Public f_gameInfoData As GameInfoData
        Public f_gameType As GameType
        Public f_gameMode As GameMode
        Public f_playerType As PlayerType
        Public f_highestLevel As Integer
        Public f_currentLevel As Integer
        Public f_NEW_LEVEL As String
        Public f_SET_CURRENT_LEVEL As String
        Public f_NEXT_GAME_LEVEL As String
        Public Shared f_NONE As GameInfo
        Public Const f_LEVEL_NAME As String = "LEVEL"

        Shared Sub New()
            GameInfo.f_NONE = New GameInfo(GameTypeFactory.getInstance().f_NONE, GameMode.f_NONE, PlayerTypesFactory.getInstance().f_PLAYER_TYPE_ONE, -1, -1)
        End Sub

        Private Sub jfields_GameInfo()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_gameInfoData = GameInfoData.getInstance()
            Me.f_NEW_LEVEL = "New Level: "
            Me.f_SET_CURRENT_LEVEL = "setCurrentLevel"
            Me.f_NEXT_GAME_LEVEL = "nextGameLevel"
        End Sub
    

        Public Sub New(ByVal gameType_ As GameType, ByVal gameMode_ As GameMode, ByVal playerType_ As PlayerType, ByVal highestLevel As Integer, ByVal currentLevel As Integer)
            Me.jfields_GameInfo()
        Me.f_gameType = gameType_
        Me.f_gameMode = gameMode_
        Me.setHighestLevel(highestLevel)
        Me.f_currentLevel = currentLevel
        Me.f_playerType = playerType_
        End Sub
    

        Public Overridable Overloads Function getGameType() As GameType
        Return Me.f_gameType
        End Function
    

        Public Overridable Overloads Function getGameMode() As GameMode
        Return Me.f_gameMode
        End Function
    

        Public Overridable Overloads Function getPlayerType() As PlayerType
        Return Me.f_playerType
        End Function
    

        Public Overridable Overloads Function getHighestLevel() As Integer
        Return Me.f_highestLevel
        End Function
    

        Public Overridable Overloads Sub setHighestLevel(ByVal highestLevel As Integer)
        Me.f_highestLevel = highestLevel
        End Sub
    

        Public Overridable Overloads Function getCurrentLevel() As Integer
        Return Me.f_currentLevel
        End Function
    

        Public Overridable Overloads Sub setCurrentLevel(ByVal currentLevel As Integer)
        Me.f_currentLevel = currentLevel
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_NEW_LEVEL).appendint(Me.getCurrentLevel())), Me, Me.f_SET_CURRENT_LEVEL)
        End Sub
    

        Public Overridable Overloads Sub nextGameLevel()
        If Me.getCurrentLevel() < Me.getHighestLevel() Then
            Me.f_currentLevel += 1
        End If
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_NEXT).append(CommonSeps.getInstance().f_SPACE).append(Me.f_NEW_LEVEL).appendint(Me.getCurrentLevel())), Me, Me.f_NEXT_GAME_LEVEL)
        End Sub
    

        Public Overridable Overloads Sub previousGameLevel()
        If Me.getCurrentLevel() > 1 Then
        Me.f_currentLevel -= 1
        End If
        End Sub
    

        Public Overridable Overloads Function isLastLevel() As Boolean
        If Me.getCurrentLevel() >= Me.getHighestLevel() Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function toHashtable() As ABHashtable
        Dim hashtable_ As ABHashtable = StdUtil.getInstance().createHashtable()
        hashtable_.put(Me.f_gameInfoData.f_GAME_TYPE, JR.toString(Me.getGameType()))
        hashtable_.put(Me.f_gameInfoData.f_GAME_MODE, JR.toString(Me.f_gameMode))
        hashtable_.put(Me.f_gameInfoData.f_PLAYER_TYPE, JR.toString(Me.f_playerType))
        hashtable_.put(Me.f_gameInfoData.f_HIGHEST_LEVEL, JInteger.toString(Me.getHighestLevel()))
        hashtable_.put(Me.f_gameInfoData.f_CURRENT_LEVEL, JInteger.toString(Me.f_currentLevel))
        Return hashtable_
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        stringBuffer.append(Me.f_gameInfoData.f_GAME_TYPE)
        stringBuffer.append(commonSeps_.f_EQUALS)
        stringBuffer.append(JR.toString(Me.getGameType()))
        stringBuffer.append(commonSeps_.f_COMMA_SEP)
        stringBuffer.append(Me.f_gameInfoData.f_GAME_MODE)
        stringBuffer.append(commonSeps_.f_EQUALS)
        stringBuffer.append(JR.toString(Me.f_gameMode))
        stringBuffer.append(commonSeps_.f_COMMA_SEP)
        stringBuffer.append(Me.f_gameInfoData.f_PLAYER_TYPE)
        stringBuffer.append(commonSeps_.f_EQUALS)
        stringBuffer.append(StringUtil.getInstance().toString(Me.f_playerType))
        stringBuffer.append(commonSeps_.f_COMMA_SEP)
        stringBuffer.append(Me.f_gameInfoData.f_HIGHEST_LEVEL)
        stringBuffer.append(commonSeps_.f_EQUALS)
        stringBuffer.appendint(Me.getHighestLevel())
        stringBuffer.append(commonSeps_.f_COMMA_SEP)
        stringBuffer.append(Me.f_gameInfoData.f_CURRENT_LEVEL)
        stringBuffer.append(commonSeps_.f_EQUALS)
        stringBuffer.appendint(Me.f_currentLevel)
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

