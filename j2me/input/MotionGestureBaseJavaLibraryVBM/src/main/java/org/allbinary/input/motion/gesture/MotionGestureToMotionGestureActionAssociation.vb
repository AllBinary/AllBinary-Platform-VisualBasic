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

    Public Class MotionGestureToMotionGestureActionAssociation
        Public f_list As BasicArrayList
        Public f_motionGestureAction As CompleteMotionGestureInputEvent
    

        Public Sub New(ByVal list As BasicArrayList, ByVal commandAction As CompleteMotionGestureInputEvent)
        Me.f_list = list
        Me.f_motionGestureAction = commandAction
        End Sub
    

        Public Overridable Overloads Function getMotionGesture() As BasicArrayList
        Return Me.f_list
        End Function
    

        Public Overridable Overloads Sub setMotionGestures(ByVal list As BasicArrayList)
        Me.f_list = list
        End Sub
    

        Public Overridable Overloads Function getCommandAction() As CompleteMotionGestureInputEvent
        Return Me.f_motionGestureAction
        End Function
    

        Public Overridable Overloads Sub setMotionGestureAction(ByVal commandAction As CompleteMotionGestureInputEvent)
        Me.f_motionGestureAction = commandAction
        End Sub
    

        Public Overridable Overloads Function isMotionGestureArrayEquals(ByVal aList As BasicArrayList) As Boolean
        Dim size As Integer = aList.size()
        If Me.f_list.size() <> size Then
            Return False
        End If
        If True Then
        Dim i As Integer = size - 1
        Do While i >= 0
            If Not JR.same(aList.f_objectArray(i), Me.f_list.f_objectArray(i)) Then
                Return False
            End If
        jcontinue1:
            i -= 1
        Loop
        End If
        jbreak1:
        Return True
        End Function
    End Class

End Namespace

