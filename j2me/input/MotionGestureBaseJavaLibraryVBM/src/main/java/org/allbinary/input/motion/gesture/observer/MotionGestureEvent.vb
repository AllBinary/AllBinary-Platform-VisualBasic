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

    Public Class MotionGestureEvent
        Inherits AllBinaryEventObject
        Public f_motionGesture As MotionGestureInput
        Public f_id As Integer
        Public f_previousPoint As GPoint
        Public f_currentPoint As GPoint
        Public f_commonLabels As CommonLabels
        Public Const f_PREVIOUS As String = " Previous: "
        Public Const f_HASHCODE As String = " hashcode: "

        Private Sub jfields_MotionGestureEvent()
            Me.f_motionGesture = TouchMotionGestureFactory.getInstance().f_NO_MOTION
            Me.f_previousPoint = PointFactory.getInstance().f_ZERO_ZERO
            Me.f_currentPoint = PointFactory.getInstance().f_ZERO_ZERO
            Me.f_commonLabels = CommonLabels.getInstance()
        End Sub
    

        Public Sub New(ByVal source As Object, ByVal id_ As Integer, ByVal motionGesture As MotionGestureInput)
            MyBase.New(source)
            Me.jfields_MotionGestureEvent()
        
        Me.f_id = id_
        Me.setMotionGesture(motionGesture)
        End Sub
    

        Public Overridable Overloads Function getMotionGesture() As MotionGestureInput
        Return Me.f_motionGesture
        End Function
    

        Public Overridable Overloads Sub setMotionGesture(ByVal motionGesture As MotionGestureInput)
        Me.f_motionGesture = motionGesture
        End Sub
    

        Public Overridable Overloads Function getPreviousPoint() As GPoint
        Return Me.f_previousPoint
        End Function
    

        Public Overridable Overloads Sub setPreviousPoint(ByVal previousPoint As GPoint)
        Me.f_previousPoint = previousPoint
        End Sub
    

        Public Overridable Overloads Function getCurrentPoint() As GPoint
        Return Me.f_currentPoint
        End Function
    

        Public Overridable Overloads Sub setCurrentPoint(ByVal currentPoint As GPoint)
        Me.f_currentPoint = currentPoint
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        stringBuffer.append(stringUtil_.toString(Me.f_motionGesture))
        stringBuffer.append(Me.f_commonLabels.f_CURRENT)
        stringBuffer.append(stringUtil_.toString(Me.f_currentPoint))
        stringBuffer.append(MotionGestureEvent.f_PREVIOUS)
        stringBuffer.append(stringUtil_.toString(Me.f_previousPoint))
        stringBuffer.append(MotionGestureEvent.f_HASHCODE)
        stringBuffer.appendint(TsUtil.getInstance().hashCode(Me))
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getId() As Integer
        Return Me.f_id
        End Function
    End Class

End Namespace

