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

    Public Class CreateGameRunnable
        Implements Runnable
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_demoGameMidlet As DemoGameMidlet
        Public f_hashtable As ABHashtable
        Public f_startGameMidletEvent As DemoGameMidletEvent

        Private Sub jfields_CreateGameRunnable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal demoGameMidlet_ As DemoGameMidlet, ByVal hashtable_ As ABHashtable)
            Me.jfields_CreateGameRunnable()
        Me.f_demoGameMidlet = demoGameMidlet_
        Me.f_hashtable = hashtable_
        Me.f_startGameMidletEvent = New DemoGameMidletEvent(Me, DemoGameMidletStateFactory.getInstance().f_START_GAME)
        End Sub
    

        Public Overridable Overloads Sub run()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
            Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
            Me.f_demoGameMidlet.commandAction(MyCommandsFactory.getInstance().f_SET_DISPLAYABLE, progressCanvas_)
            Me.f_demoGameMidlet.stopGameCanvasRunnableInterface()
            Me.f_demoGameMidlet.setGameCanvasRunnableInterface(Me.f_demoGameMidlet.createGameCanvasRunnableInterface())
            Me.f_demoGameMidlet.getGameCanvasRunnableInterface().setLoadStateHashtable(Me.f_hashtable)
            Me.f_demoGameMidlet.startGameCanvasRunnableInterface()
            DemoGameMidletEventHandler.getInstance().fireEvent(Me.f_startGameMidletEvent)
            Me.f_logUtil.putF(Me.f_commonStrings.f_END_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_RUN, e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

