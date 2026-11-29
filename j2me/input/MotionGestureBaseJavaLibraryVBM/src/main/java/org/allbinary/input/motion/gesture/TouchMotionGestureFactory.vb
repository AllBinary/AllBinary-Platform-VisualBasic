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

    Public Class TouchMotionGestureFactory
        Public f_LEFT As MotionGestureInput
        Public f_RIGHT As MotionGestureInput
        Public f_UP As MotionGestureInput
        Public f_DOWN As MotionGestureInput
        Public f_PRESSED As MotionGestureInput
        Public f_RELEASED As MotionGestureInput
        Public f_DIAGONAL_DOWN_RIGHT As MotionGestureInput
        Public f_DIAGONAL_DOWN_LEFT As MotionGestureInput
        Public f_DIAGONAL_UP_RIGHT As MotionGestureInput
        Public f_DIAGONAL_UP_LEFT As MotionGestureInput
        Public f_SCROLL_UP As MotionGestureInput
        Public f_SCROLL_DOWN As MotionGestureInput
        Public f_NO_MOTION As MotionGestureInput
        Public f_LAST_MOTION As MotionGestureInput
        Public Shared f_instance As Object

        Shared Sub New()
            TouchMotionGestureFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getInstance() As TouchMotionGestureFactory
        If JR.same(TouchMotionGestureFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            TouchMotionGestureFactory.f_instance = New TouchMotionGestureFactory()
        End If
        Return CType(TouchMotionGestureFactory.f_instance, TouchMotionGestureFactory)
        End Function
    

        Public Sub New()
        Dim MAX As Integer = InputFactory.getInstance().f_MAX
        Me.f_LEFT = New MotionGestureInput(MAX - 3, "Left Touch")
        Me.f_RIGHT = New MotionGestureInput(MAX - 4, "Right Touch")
        Me.f_UP = New MotionGestureInput(MAX - 5, "Up Touch")
        Me.f_DOWN = New MotionGestureInput(MAX - 6, "Down Touch")
        Me.f_PRESSED = New MotionGestureInput(MAX - 7, "Screen Press")
        Me.f_RELEASED = New MotionGestureInput(MAX - 8, "Released")
        Me.f_DIAGONAL_DOWN_RIGHT = New MotionGestureInput(MAX - 9, "Diagonal Dn R")
        Me.f_DIAGONAL_DOWN_LEFT = New MotionGestureInput(MAX - 10, "Diagonal Dn L")
        Me.f_DIAGONAL_UP_RIGHT = New MotionGestureInput(MAX - 11, "Diagonal Up R")
        Me.f_DIAGONAL_UP_LEFT = New MotionGestureInput(MAX - 12, "Diagonal Up L")
        Me.f_SCROLL_UP = New MotionGestureInput(MAX - 13, "Scroll Up")
        Me.f_SCROLL_DOWN = New MotionGestureInput(MAX - 14, "Scroll Down")
        Me.f_NO_MOTION = New MotionGestureInput(MAX - 2, "No Motion")
        Me.f_LAST_MOTION = New MotionGestureInput(MAX - 19, "Last Motion")
        End Sub
    End Class

End Namespace

