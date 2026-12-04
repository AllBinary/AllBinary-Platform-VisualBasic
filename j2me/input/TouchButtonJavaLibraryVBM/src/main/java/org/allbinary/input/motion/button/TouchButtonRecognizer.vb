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

    Public Class TouchButtonRecognizer
        Public f_logUtil As LogUtil
        Public f_rectangleCollisionUtil As RectangleCollisionUtil
        Public f_upGameKeyEventHandler As UpGameKeyEventHandler
        Public f_downGameKeyEventHandler As DownGameKeyEventHandler
        Public f_lastPressedTouchButtonInput As TouchButtonInput
        Public f_currentlyPressedTouchButtonSingleton As CurrentlyPressedTouchButtonSingleton
        Public f_releaseHelper As ReleaseHelper

        Private Sub jfields_TouchButtonRecognizer()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_rectangleCollisionUtil = RectangleCollisionUtil.getInstance()
            Me.f_upGameKeyEventHandler = UpGameKeyEventHandler.getInstance()
            Me.f_downGameKeyEventHandler = DownGameKeyEventHandler.getInstance()
            Me.f_lastPressedTouchButtonInput = BasicTouchInputFactory.getInstance().f_NONE
            Me.f_currentlyPressedTouchButtonSingleton = CurrentlyPressedTouchButtonSingleton.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_TouchButtonRecognizer()
        If TouchScreenFactory.getInstance().isMultiTouch() Then
            Me.f_releaseHelper = New MultitouchReleaseHelper(Me)
        Else
            Me.f_releaseHelper = New ReleaseHelper(Me)
        End If
        End Sub
    

        Public Overloads Sub processRelease(ByVal touchButtonInput_ As TouchButtonInput, ByVal deviceId As Integer)
        Me.f_releaseHelper.release(touchButtonInput_, deviceId)
        Dim gameKeyEvent_ As GameKeyEvent = touchButtonInput_.getGameKeyEvent()
        Me.f_upGameKeyEventHandler.fireEvent(gameKeyEvent_)
        Me.f_upGameKeyEventHandler.getInstanceForDevice(deviceId).fireEvent(gameKeyEvent_)
        Me.f_currentlyPressedTouchButtonSingleton.remove(touchButtonInput_)
        End Sub
    

        Public Overridable Overloads Function releaseTouchButtonInput(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer) As Boolean
        Dim touchButtonInput_ As TouchButtonInput = Me.f_lastPressedTouchButtonInput
        If Me.f_currentlyPressedTouchButtonSingleton.contains(touchButtonInput_) Then
            Me.f_lastPressedTouchButtonInput = BasicTouchInputFactory.getInstance().f_NONE
            Me.processRelease(touchButtonInput_, deviceId)
            Return True
        Else
            Dim list As BasicArrayList = TouchButtonFactory.getInstance().getList()
            Dim rectangle_ As Rectangle = Nothing
            Dim point As GPoint = Nothing
            Dim touchButton_ As TouchButton = Nothing
            If True Then
            Dim index As Integer = list.size() - 1
            Do While index >= 0
                touchButton_ = CType(list.f_objectArray(index), TouchButton)
                rectangle_ = touchButton_.getRectangle()
                point = rectangle_.getPoint()
                If Me.f_rectangleCollisionUtil.isInside(point.getX(), point.getY(), rectangle_.getMaxX(), rectangle_.getMaxY(), x, y) Then
                    touchButtonInput_ = touchButton_.getTouchButtonInput()
                    Me.processRelease(touchButtonInput_, deviceId)
                    Return True
                End If
            jcontinue1:
                index -= 1
            Loop
            End If
            jbreak1:
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function pressTouchButtonInput(ByVal x As Integer, ByVal y As Integer, ByVal deviceId As Integer) As Boolean
        Dim list As BasicArrayList = TouchButtonFactory.getInstance().getList()
        Dim rectangle_ As Rectangle = Nothing
        Dim point As GPoint = Nothing
        Dim touchButton_ As TouchButton = Nothing
        Dim touchButtonInput_ As TouchButtonInput = Nothing
        Dim gameKeyEvent_ As GameKeyEvent = Nothing
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            touchButton_ = CType(list.f_objectArray(index), TouchButton)
            rectangle_ = touchButton_.getRectangle()
            point = rectangle_.getPoint()
            If Me.f_rectangleCollisionUtil.isInside(point.getX(), point.getY(), rectangle_.getMaxX(), rectangle_.getMaxY(), x, y) Then
                touchButtonInput_ = touchButton_.getTouchButtonInput()
                If Not (Me.f_currentlyPressedTouchButtonSingleton.contains(touchButtonInput_)) Then
                    Me.f_releaseHelper.release(touchButtonInput_, deviceId)
                    Me.f_lastPressedTouchButtonInput = touchButtonInput_
                    Me.f_currentlyPressedTouchButtonSingleton.add(touchButtonInput_)
                    gameKeyEvent_ = touchButtonInput_.getGameKeyEvent()
                    Me.f_downGameKeyEventHandler.fireEvent(gameKeyEvent_)
                    Me.f_downGameKeyEventHandler.getInstanceForDevice(deviceId).fireEvent(gameKeyEvent_)
                End If
                Return True
            End If
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        Return False
        End Function
    End Class

End Namespace

