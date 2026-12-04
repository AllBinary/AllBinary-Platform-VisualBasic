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

    Public Class DefaultGameInitializationListener
        Implements GameInitializedListenerInterface
        Public f_logUtil As LogUtil
        Public f_swtJOGLProcessor As SWTJOGLProcessor
        Public f_firstTime As Boolean

        Private Sub jfields_DefaultGameInitializationListener()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_swtJOGLProcessor = SWTJOGLProcessor.getInstance()
            Me.f_firstTime = True
        End Sub
    

        Public Sub New()
            Me.jfields_DefaultGameInitializationListener()
        Dim gameInitializedEventHandler_ As GameInitializedEventHandler = GameInitializedEventHandler.getInstance()
        gameInitializedEventHandler_.removeAllListeners()
        gameInitializedEventHandler_.addListenerInterface(CType(Me, GameInitializedListenerInterface))
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onGameInitialized(ByVal gameInitializedEvent_ As GameInitializedEvent)
        Dim ON_GAME_INITIALIZED As String = "onGameInitialized"
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Me.f_logUtil.putF(commonStrings_.f_START, Me, ON_GAME_INITIALIZED)
            Do While Not (Me.f_swtJOGLProcessor.isHolderCreated())
                Me.f_logUtil.putF(commonStrings_.f_UPDATE, Me, ON_GAME_INITIALIZED)
                Thread.sleep(20)
            jcontinue1:
            Loop
            jbreak1:
            FeatureResourceInitializationUtil.getInstance().init(gameInitializedEvent_.getLevel())
            If Me.f_firstTime Then
                Me.f_firstTime = False
            Else
                Me.f_swtJOGLProcessor.onSurfaceChanged()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, ON_GAME_INITIALIZED, e)
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_GameInitializedListenerInterface_onGameInitialized_1(ByVal jp0 As GameInitializedEvent) Implements GameInitializedListenerInterface.onGameInitialized
            Me.onGameInitialized(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

