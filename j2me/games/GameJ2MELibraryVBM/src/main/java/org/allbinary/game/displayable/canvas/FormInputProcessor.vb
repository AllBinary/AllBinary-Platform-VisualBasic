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

    Public Class FormInputProcessor
        Inherits InputProcessor
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_gameKeyEventFactory As GameKeyEventFactory
        Public f_downKeyEventHandler As DownKeyEventHandler
        Public f_upGameKeyEventHandler As UpGameKeyEventHandler
        Public f_inputFactory As InputFactory
        Public f_platformKeyFactory As PlatformKeyFactory
        Public f_allBinaryGameCanvas As AllBinaryGameCanvas

        Private Sub jfields_FormInputProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_gameKeyEventFactory = GameKeyEventFactory.getInstance()
            Me.f_downKeyEventHandler = DownKeyEventHandler.getInstance()
            Me.f_upGameKeyEventHandler = UpGameKeyEventHandler.getInstance()
            Me.f_inputFactory = InputFactory.getInstance()
            Me.f_platformKeyFactory = PlatformKeyFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
            Me.jfields_FormInputProcessor()
        Me.f_allBinaryGameCanvas = allBinaryGameCanvas_
        End Sub
    

        Public Overloads Overrides Sub keyPressedByDevice(ByVal keyCode As Integer, ByVal deviceId As Integer)
        Try
            PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_inputFactory.f_KEY_CODE_LABEL).appendint(keyCode).append(CommonSeps.getInstance().f_SPACE).append(Me.f_inputFactory.f_DEVICE_ID_LABEL).appendint(deviceId)), Me, Me.f_gameInputStrings.f_KEY_PRESSED)
            Dim input_ As Input = Me.f_inputFactory.getInstanceById(keyCode)
            Dim gameKeyEvent_ As GameKeyEvent = Me.f_gameKeyEventFactory.getInstanceForInput(Me.f_allBinaryGameCanvas, input_)
            Me.f_downKeyEventHandler.fireEventForGameKeyEvent(gameKeyEvent_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_ADD_KEY_EVENT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub keyReleasedByDevice(ByVal canvas_ As Canvas, ByVal keyCode As Integer, ByVal deviceId As Integer)
        Try
            Dim input_ As Input = Me.f_inputFactory.getInstanceById(keyCode)
            If Me.f_platformKeyFactory.isEnter(input_) Then
                PreLogUtil.put(JR.toString(New StringMaker().append(Me.f_inputFactory.f_KEY_CODE_LABEL).appendint(keyCode).append(CommonSeps.getInstance().f_SPACE).append(Me.f_inputFactory.f_DEVICE_ID_LABEL).appendint(deviceId)), Me, Me.f_gameInputStrings.f_KEY_RELEASED)
                Dim gameKey_ As GameKey = GameKeyFactory.getInstance().f_KEY_NUM0
                Dim gameKeyEventSourceInterface_ As GameKeyEventSourceInterface = CType(canvas_, GameKeyEventSourceInterface)
                Dim gameKeyEvent_ As GameKeyEvent = Me.f_gameKeyEventFactory.getInstanceForInput(gameKeyEventSourceInterface_, gameKey_)
                Me.f_upGameKeyEventHandler.fireEvent(gameKeyEvent_)
                Me.f_upGameKeyEventHandler.getInstanceForDevice(deviceId).fireEvent(gameKeyEvent_)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_ADD_KEY_EVENT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

