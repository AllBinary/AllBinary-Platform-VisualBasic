' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class BaseGameBehavior
        Inherits DemoGameBehavior
        Public Shared f_instanceC As BaseGameBehavior

        Shared Sub New()
            BaseGameBehavior.f_instanceC = New BaseGameBehavior()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As DemoGameBehavior
        Return BaseGameBehavior.f_instanceC
        End Function
    

        Public Overloads Overrides Sub init()
        Dim gameAdState_ As GameAdState = GameAdStateFactory.getInstance().getCurrentInstance()
        gameAdState_.playingAdState()
        End Sub
    

        Public Overloads Overrides Sub pause(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        Dim features_ As Features = Features.getInstance()
        If features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL_AS_GAME_THREAD) Then
            Dim currentDisplayableFactory_ As CurrentDisplayableFactory = CurrentDisplayableFactory.getInstance()
            currentDisplayableFactory_.setRunnable(allBinaryGameCanvas_.f_gamePauseRunnable)
        End If
        End Sub
    

        Public Overloads Overrides Sub unPause(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        If Features.getInstance().isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL_AS_GAME_THREAD) Then
            Dim currentDisplayableFactory_ As CurrentDisplayableFactory = CurrentDisplayableFactory.getInstance()
            currentDisplayableFactory_.setRunnable(allBinaryGameCanvas_.f_gameRunnable)
            currentDisplayableFactory_.setDisplayable(allBinaryGameCanvas_)
        End If
        End Sub
    

        Public Overloads Overrides Sub updateTouch(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        allBinaryGameCanvas_.updateTouch2()
        End Sub
    

        Public Overloads Overrides Sub updateScreenButtonPaintable(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        allBinaryGameCanvas_.updateScreenButtonPaintable2()
        End Sub
    

        Public Overloads Overrides Sub setGameState(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        allBinaryGameCanvas_.updateGameState()
        End Sub
    

        Public Overloads Overrides Sub removeAllGameKeyInputListeners(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        allBinaryGameCanvas_.removeAllGameKeyInputListeners2()
        End Sub
    

        Public Overloads Overrides Sub updateEndGameProcessor(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        allBinaryGameCanvas_.updateEndGameProcessor2()
        End Sub
    

        Public Overloads Overrides Sub buildGame(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        allBinaryGameCanvas_.buildGame2()
        End Sub
    

        Public Overloads Overrides Sub run(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
        allBinaryGameCanvas_.run2()
        End Sub
    

        Public Overloads Overrides Sub setHighScore(ByVal abeClientInformation As AbeClientInformationInterface, ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas, ByVal name As String, ByVal score As Long, ByVal autoSubmit As Boolean, ByVal isLast As Boolean)
        allBinaryGameCanvas_.setHighScore2(abeClientInformation, name, score, autoSubmit, isLast)
        End Sub
    End Class

End Namespace

