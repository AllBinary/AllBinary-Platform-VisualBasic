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

    Public Class CompleteMotionGestureInputToGameMotionGestureInput
        Public f_logUtil As LogUtil
        Public Shared f_instance As CompleteMotionGestureInputToGameMotionGestureInput

        Shared Sub New()
            CompleteMotionGestureInputToGameMotionGestureInput.f_instance = New CompleteMotionGestureInputToGameMotionGestureInput()
        End Sub

        Public Sub New()
            Me.jfields_CompleteMotionGestureInputToGameMotionGestureInput()
        End Sub

        Private Sub jfields_CompleteMotionGestureInputToGameMotionGestureInput()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CompleteMotionGestureInputToGameMotionGestureInput
        Return CompleteMotionGestureInputToGameMotionGestureInput.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            PreLogUtil.put("Compound Motion Gestures", Me, commonStrings_.f_INIT)
            Dim motionGestureConfiguration_ As MotionGestureConfiguration = MotionGestureConfigurationFactory.getInstance()
            Dim touchMotionGestureFactory_ As TouchMotionGestureFactory = TouchMotionGestureFactory.getInstance()
            Dim list As BasicArrayList = New BasicArrayListD()
            list.add(touchMotionGestureFactory_.f_DIAGONAL_DOWN_LEFT)
            motionGestureConfiguration_.addMotionGestureAction(list, DiagonalDownLeftTouchInputToGameKeyEventAction.getInstance())
            list = New BasicArrayListD()
            list.add(touchMotionGestureFactory_.f_DIAGONAL_DOWN_RIGHT)
            motionGestureConfiguration_.addMotionGestureAction(list, DiagonalDownRightTouchInputToGameKeyEventAction.getInstance())
            list = New BasicArrayListD()
            list.add(touchMotionGestureFactory_.f_DIAGONAL_UP_LEFT)
            motionGestureConfiguration_.addMotionGestureAction(list, DiagonalUpLeftTouchInputToGameKeyEventAction.getInstance())
            list = New BasicArrayListD()
            list.add(touchMotionGestureFactory_.f_DIAGONAL_UP_RIGHT)
            motionGestureConfiguration_.addMotionGestureAction(list, DiagonalUpRightTouchInputToGameKeyEventAction.getInstance())
            list = New BasicArrayListD()
            list.add(touchMotionGestureFactory_.f_LEFT)
            motionGestureConfiguration_.addMotionGestureAction(list, LeftTouchInputToGameKeyEventAction.getInstance())
            list = New BasicArrayListD()
            list.add(touchMotionGestureFactory_.f_RIGHT)
            motionGestureConfiguration_.addMotionGestureAction(list, RightTouchInputToGameKeyEventAction.getInstance())
            list = New BasicArrayListD()
            list.add(touchMotionGestureFactory_.f_DOWN)
            motionGestureConfiguration_.addMotionGestureAction(list, DownTouchInputToGameKeyEventAction.getInstance())
            list = New BasicArrayListD()
            list.add(touchMotionGestureFactory_.f_UP)
            motionGestureConfiguration_.addMotionGestureAction(list, UpTouchInputToGameKeyEventAction.getInstance())
            list = New BasicArrayListD()
            list.add(touchMotionGestureFactory_.f_RELEASED)
            motionGestureConfiguration_.addMotionGestureAction(list, ReleaseTouchInputToGameKeyEventAction.getInstance())
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

