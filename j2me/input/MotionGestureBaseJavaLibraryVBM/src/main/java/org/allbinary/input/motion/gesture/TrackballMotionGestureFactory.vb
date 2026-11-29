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

    Public Class TrackballMotionGestureFactory
        Public f_LEFT As MotionGestureInput
        Public f_RIGHT As MotionGestureInput
        Public f_UP As MotionGestureInput
        Public f_DOWN As MotionGestureInput
        Public Shared f_instance As Object

        Shared Sub New()
            TrackballMotionGestureFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Shared Overloads Function getInstance() As TrackballMotionGestureFactory
        If JR.same(TrackballMotionGestureFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            TrackballMotionGestureFactory.f_instance = New TrackballMotionGestureFactory()
        End If
        Return CType(TrackballMotionGestureFactory.f_instance, TrackballMotionGestureFactory)
        End Function
    

        Public Sub New()
        Dim MAX As Integer = InputFactory.getInstance().f_MAX
        Me.f_LEFT = New MotionGestureInput(MAX - 26, "L Trackball")
        Me.f_RIGHT = New MotionGestureInput(MAX - 27, "R Trackball")
        Me.f_UP = New MotionGestureInput(MAX - 28, "Up Trackball")
        Me.f_DOWN = New MotionGestureInput(MAX - 29, "D Trackball")
        End Sub
    End Class

End Namespace

