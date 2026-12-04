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

    Public Class ReleaseTouchInputToGameKeyEventAction
        Inherits GameKeyCompleteMotionGestureInputEvent
        Public f_NONE As GameKey
        Public Shared f_instance As Object

        Shared Sub New()
            ReleaseTouchInputToGameKeyEventAction.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_ReleaseTouchInputToGameKeyEventAction()
            Me.f_NONE = GameKeyFactory.getInstance().f_NONE
        End Sub
    

        Public Shared Overloads Function getInstance() As GameKeyCompleteMotionGestureInputEvent
        If JR.same(ReleaseTouchInputToGameKeyEventAction.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            ReleaseTouchInputToGameKeyEventAction.f_instance = New ReleaseTouchInputToGameKeyEventAction()
        End If
        Return CType(ReleaseTouchInputToGameKeyEventAction.f_instance, GameKeyCompleteMotionGestureInputEvent)
        End Function
    

        Public Sub New()
            MyBase.New("Release Action", TouchMotionGestureFactory.getInstance().f_RELEASED, PlatformInputMappingFactory.getInstance().getPersistentInputMappingInstance().getInputMapping())
            Me.jfields_ReleaseTouchInputToGameKeyEventAction()
        
        Try
            Me.setGameKey(Me.f_NONE)
            Me.setGameKeyEvent(GameKeyEventFactory.getInstance().getInstanceForInput(Me, Me.f_NONE))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub update()
        End Sub
    End Class

End Namespace

