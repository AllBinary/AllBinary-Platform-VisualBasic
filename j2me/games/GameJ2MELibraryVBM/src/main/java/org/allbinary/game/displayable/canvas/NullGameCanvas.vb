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

    Public Class NullGameCanvas
        Inherits AllBinaryGameCanvas
        Public f_runningNull As Boolean
        Public Shared f_instance As Object
        Public Const f_NO_GAME As String = "No Background Game"
        Public Const f_TYPE As Integer = 1

        Shared Sub New()
            NullGameCanvas.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_NullGameCanvas()
            Me.f_runningNull = True
        End Sub
    

        Public Shared Overloads Function createNull() As NullGameCanvas
        Try
            Return New NullGameCanvas(AllBinaryGameLayerManager.getNullInstance())
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            LogUtil.getInstance().put(CommonStrings.getInstance().f_EXCEPTION, "NullGameCanvas", CommonStrings.getInstance().f_GET_INSTANCE, e)
            Throw JR.toThrow(New JRuntimeException())
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Shared Overloads Function getInstance() As NullGameCanvas
        If JR.same(NullGameCanvas.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            NullGameCanvas.f_instance = NullGameCanvas.createNull()
        End If
        Return CType(NullGameCanvas.f_instance, NullGameCanvas)
        End Function
    

        Public Shared Overloads Function createCanvas(ByVal gameLayerManager As AllBinaryGameLayerManager) As NullGameCanvas
        Dim nullGameCanvas_ As NullGameCanvas = New NullGameCanvas(gameLayerManager)
        nullGameCanvas_.setInitialized(True)
        nullGameCanvas_.setTitle(NullGameCanvas.f_NO_GAME)
        Return nullGameCanvas_
        End Function
    

        Public Sub New(ByVal gameLayerManager As AllBinaryGameLayerManager)
            MyBase.New(NullCommandListener.f_NULL_COMMAND_LISTENER, gameLayerManager, NoHighScoresFactory.getInstance(), BasicBuildGameInitializerFactory.f_NULL_BASE_BUILD_GMAE_INITIALIZER_FACTORY, False)
            Me.jfields_NullGameCanvas()
        
        MyBase.setWait(1200)
        End Sub
    

        Public Overloads Overrides Function isGameOver() As Boolean
        Return False
        End Function
    

        Public Overloads Overrides Sub setRunning(ByVal running As Boolean)
        Me.f_runningNull = running
        End Sub
    

        Public Overloads Overrides Function isRunning() As Boolean
        Return Me.f_runningNull
        End Function
    

        Public Overloads Overrides Sub pause()
        Me.setPaused(True)
        End Sub
    

        Public Overloads Overrides Sub unPause()
        Me.setPaused(False)
        End Sub
    

        Public Overloads Overrides Sub initCommands(ByVal cmdListener As CommandListener)
        Me.removeAllCommands()
        Me.setCommandListener(cmdListener)
        End Sub
    

        Public Overloads Overrides Sub buildGameInit(ByVal isProgress As Boolean)
        End Sub
    

        Public Overloads Overrides Sub draw(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overloads Overrides Sub run()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START_RUNNABLE, Me, Me.f_commonStrings.f_RUN)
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
    

        Public Overloads Overrides Function [getType]() As Integer
        Return NullGameCanvas.f_TYPE
        End Function
    End Class

End Namespace

