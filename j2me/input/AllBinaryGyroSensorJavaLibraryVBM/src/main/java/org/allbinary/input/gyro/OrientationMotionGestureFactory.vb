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

    Public Class OrientationMotionGestureFactory
        Public f_LEFT As MotionGestureInput
        Public f_RIGHT As MotionGestureInput
        Public f_UP As MotionGestureInput
        Public f_DOWN As MotionGestureInput
        Public f_ROLL_LEFT As MotionGestureInput
        Public f_ROLL_RIGHT As MotionGestureInput
        Public Shared f_instance As Object

        Shared Sub New()
            OrientationMotionGestureFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getInstance() As OrientationMotionGestureFactory
        If JR.same(OrientationMotionGestureFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            OrientationMotionGestureFactory.f_instance = New OrientationMotionGestureFactory()
        End If
        Return CType(OrientationMotionGestureFactory.f_instance, OrientationMotionGestureFactory)
        End Function
    

        Public Sub New()
        Dim MAX As Integer = InputFactory.getInstance().f_MAX
        Me.f_LEFT = New MotionGestureInput(MAX - 20, "Left Orient")
        Me.f_RIGHT = New MotionGestureInput(MAX - 21, "Right Orient")
        Me.f_UP = New MotionGestureInput(MAX - 22, "Up Orient")
        Me.f_DOWN = New MotionGestureInput(MAX - 23, "Down Orient")
        Me.f_ROLL_LEFT = New MotionGestureInput(MAX - 24, "Roll Left")
        Me.f_ROLL_RIGHT = New MotionGestureInput(MAX - 25, "Roll Right")
        End Sub
    End Class

End Namespace

