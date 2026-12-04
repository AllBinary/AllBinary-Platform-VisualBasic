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

    Public Class TouchButtonInput
        Inherits Input
        Implements GameKeyEventSourceInterface
        Public f_logUtil As LogUtil
        Public f_gameKeyEventFactory As GameKeyEventFactory
        Public f_TOUCH_BUTTON_SOURCE_ID As Integer
        Public f_gameKeyEvent As GameKeyEvent

        Private Sub jfields_TouchButtonInput()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_gameKeyEventFactory = GameKeyEventFactory.getInstance()
            Me.f_TOUCH_BUTTON_SOURCE_ID = Me.f_gameKeyEventFactory.f_TOUCH_BUTTON_SOURCE_ID
            Me.f_gameKeyEvent = GameKeyEvent.f_NONE
        End Sub
    

        Public Sub New(ByVal id_ As Integer, ByVal name As String)
            MyBase.New(id_, name)
            Me.jfields_TouchButtonInput()
        
        Dim inputFactory_ As InputFactory = InputFactory.getInstance()
        inputFactory_.add(Me.getId(), Me)
        End Sub
    

        Public Overloads Sub update(ByVal inputToGameKeyMapping_ As InputToGameKeyMapping)
        Try
            Dim gameKey_ As GameKey = inputToGameKeyMapping_.getInstance(Me.getId())
            Me.f_gameKeyEvent = Me.f_gameKeyEventFactory.getInstanceForInput(Me, gameKey_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_UPDATE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function getSourceId() As Integer
        Return Me.f_TOUCH_BUTTON_SOURCE_ID
        End Function
    

        Public Overloads Function getGameKeyEvent() As GameKeyEvent
        Return Me.f_gameKeyEvent
        End Function

        Private Function jimpl_GameKeyEventSourceInterface_getSourceId_1() As Integer Implements GameKeyEventSourceInterface.getSourceId
            Return Me.getSourceId()
        End Function
    End Class

End Namespace

