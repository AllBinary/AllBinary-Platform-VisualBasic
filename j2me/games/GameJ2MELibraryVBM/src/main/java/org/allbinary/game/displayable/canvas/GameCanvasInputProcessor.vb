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

    Public Class GameCanvasInputProcessor
        Inherits InputProcessor
        Public f_logUtil As LogUtil
        Public f_allBinaryGameCanvas As AllBinaryGameCanvas
        Public f_downGameKeyEventHandler As DownGameKeyEventHandler
        Public f_upGameKeyEventHandler As UpGameKeyEventHandler
        Public f_downKeyEventHandler As DownKeyEventHandler
        Public f_smallIntegerSingletonFactory As SmallIntegerSingletonFactory
        Public f_inputToGameKeyMapping As InputToGameKeyMapping
        Public f_NONE As GameKey
        Public f_gameKeyEventFactory As GameKeyEventFactory

        Private Sub jfields_GameCanvasInputProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_downGameKeyEventHandler = DownGameKeyEventHandler.getInstance()
            Me.f_upGameKeyEventHandler = UpGameKeyEventHandler.getInstance()
            Me.f_downKeyEventHandler = DownKeyEventHandler.getInstance()
            Me.f_smallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
            Me.f_inputToGameKeyMapping = PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance().getInputMapping()
            Me.f_NONE = GameKeyFactory.getInstance().f_NONE
            Me.f_gameKeyEventFactory = GameKeyEventFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
            Me.jfields_GameCanvasInputProcessor()
        Me.f_allBinaryGameCanvas = allBinaryGameCanvas_
        Me.f_inputToGameKeyMapping.init(Me.f_allBinaryGameCanvas)
        End Sub
    

        Public Overloads Overrides Sub keyPressedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        Try
            Dim gameKey_ As GameKey = Me.f_inputToGameKeyMapping.getInstanceForCanvas(Me.f_allBinaryGameCanvas, keyCode)
            If Not JR.same(gameKey_, Me.f_NONE) Then
                Dim gameKeyEvent_ As GameKeyEvent = Me.f_gameKeyEventFactory.getInstanceForInput(Me.f_allBinaryGameCanvas, gameKey_)
                Me.f_downGameKeyEventHandler.fireEvent(gameKeyEvent_)
                Me.f_downGameKeyEventHandler.getInstanceForDevice(deviceId).fireEvent(gameKeyEvent_)
            Else
                Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_gameInputStrings.f_NO_KEY).appendint(keyCode)), Me, Me.f_gameInputStrings.f_ADD_KEY_EVENT)
            End If
            Dim keyCodeAsInteger As Object = Me.f_smallIntegerSingletonFactory.getAtNoThrow(keyCode)
            Me.f_downKeyEventHandler.fireEventI(keyCodeAsInteger)
            Me.f_downKeyEventHandler.getInstanceForDevice(deviceId).fireEventI(keyCodeAsInteger)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put("Key Event Error", Me, Me.f_gameInputStrings.f_ADD_KEY_EVENT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub keyReleasedByDevice(ByVal canvas_ As Canvas, ByVal keyCode As Integer, ByVal deviceId As Integer)
        Me.removeGameKeyEvent(canvas_, keyCode, deviceId, False)
        End Sub
    

        Public Overloads Sub removeGameKeyEvent(ByVal canvas_ As Canvas, ByVal keyCode As Integer, ByVal deviceId As Integer, ByVal repeated As Boolean)
        Try
            Dim gameKey_ As GameKey = Me.f_inputToGameKeyMapping.getInstanceForCanvas(canvas_, keyCode)
            If Not JR.same(gameKey_, Me.f_NONE) Then
                Dim gameKeyEventSourceInterface_ As GameKeyEventSourceInterface = CType(canvas_, GameKeyEventSourceInterface)
                Dim gameKeyEvent_ As GameKeyEvent = Me.f_gameKeyEventFactory.getInstanceForInput(gameKeyEventSourceInterface_, gameKey_)
                Me.f_upGameKeyEventHandler.fireEvent(gameKeyEvent_)
                Me.f_upGameKeyEventHandler.getInstanceForDevice(deviceId).fireEvent(gameKeyEvent_)
            Else
                Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_gameInputStrings.f_NO_KEY).appendint(keyCode)), Me, Me.f_gameInputStrings.f_REMOVE_KEY_EVENT)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put("Key Event Error", Me, Me.f_gameInputStrings.f_REMOVE_KEY_EVENT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

