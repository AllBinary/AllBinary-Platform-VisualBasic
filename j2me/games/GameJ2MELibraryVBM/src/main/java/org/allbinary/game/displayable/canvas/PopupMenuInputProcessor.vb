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

    Public Class PopupMenuInputProcessor
        Inherits BasicMenuInputProcessor
        Public f_rectangleCollisionUtil As RectangleCollisionUtil
        Public f_CLICK_DELAY As Integer
        Public f_clickTimeHelper As TimeDelayHelper
        Public f_rectangle As Rectangle

        Private Sub jfields_PopupMenuInputProcessor()
            Me.f_rectangleCollisionUtil = RectangleCollisionUtil.getInstance()
            Me.f_CLICK_DELAY = 120
            Me.f_clickTimeHelper = New TimeDelayHelper(Me.f_CLICK_DELAY)
        End Sub
    

        Public Sub New(ByVal gameKeyEventList As BasicArrayList, ByVal playerInputId As Integer, ByVal gameCanvas As MyCanvas, ByVal rectangle_ As Rectangle)
            MyBase.New(gameKeyEventList, playerInputId, gameCanvas)
            Me.jfields_PopupMenuInputProcessor()
        
        Me.f_rectangle = rectangle_
        End Sub
    

        Public Overridable Overloads Sub init(ByVal rectangle_ As Rectangle)
        Me.f_rectangle = rectangle_
        End Sub
    

        Public Overridable Overloads Function processInput(ByVal key As Integer) As Integer
        If key = Canvas.f_KEY_STAR Then
            Dim gameCanvas As AllBinaryGameCanvas = CType(Me.getCanvas(), AllBinaryGameCanvas)
            gameCanvas.toggleMenu()
            Return 1
        End If
        Return 0
        End Function
    

        Public Overloads Overrides Function processInputList() As Integer
        Try
            Dim motionInputsIndex As Integer = Me.processMotionInputs()
            Dim list As BasicArrayList = Me.getGameKeyEventList()
            Dim size As Integer = list.size()
            Dim key As Integer = 0
            Dim gameKeyEvent_ As GameKeyEvent = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                gameKeyEvent_ = CType(list.f_objectArray(index), GameKeyEvent)
                If gameKeyEvent_ IsNot Nothing Then
                    key = gameKeyEvent_.getKey()
                    If Me.processInput(key) = 1 Then
                        GoTo jbreak1
                    End If
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Me.clear()
            If (size > 0) OrElse (motionInputsIndex >= 0) Then
                Return 1
            Else
                Return -1
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, GameInputStrings.getInstance().f_PROCESS_INPUT, e)
            Return -1
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function processMotionInputs() As Integer
        Dim lastIndex As Integer = Me.f_motionGestureEventList.size() - 1
        If lastIndex >= 0 Then
            Dim motionGestureEvent_ As MotionGestureEvent = CType(Me.f_motionGestureEventList.f_objectArray(lastIndex), MotionGestureEvent)
            Me.processMotionInput(motionGestureEvent_)
        End If
        Me.f_motionGestureEventList.clear()
        Return lastIndex
        End Function
    

        Public Overridable Overloads Sub processMotionInput(ByVal motionGestureEvent_ As MotionGestureEvent)
        If motionGestureEvent_ Is Nothing Then
            Me.f_logUtil.putF("Exception: Bug", Me, Me.f_gameInputStrings.f_PROCESS_MOTION_INPUT)
            Return
        End If
        Dim touchMotionGestureFactory_ As TouchMotionGestureFactory = TouchMotionGestureFactory.getInstance()
        Dim motionGestureInput_ As MotionGestureInput = motionGestureEvent_.getMotionGesture()
        If JR.same(motionGestureInput_, touchMotionGestureFactory_.f_RELEASED) Then
            Dim point As GPoint = motionGestureEvent_.getCurrentPoint()
            Dim rectPoint As GPoint = Me.f_rectangle.getPoint()
            If Me.f_rectangleCollisionUtil.isInside(rectPoint.getX(), rectPoint.getY(), Me.f_rectangle.getMaxX() + 20, Me.f_rectangle.getMaxY(), point.getX(), point.getY()) Then
                If Me.f_clickTimeHelper.isTimeTNT() Then
                    Dim gameCanvas As AllBinaryGameCanvas = CType(Me.getCanvas(), AllBinaryGameCanvas)
                    gameCanvas.toggleMenu()
                End If
            End If
        End If
        End Sub
    End Class

End Namespace

