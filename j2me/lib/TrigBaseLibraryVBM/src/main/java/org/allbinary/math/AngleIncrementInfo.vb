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

    Public Class AngleIncrementInfo
        Public f_angleIncrement As Short
        Public f_DOWN_FRAME As Object
        Public f_UP_FRAME As Object
        Public f_LEFT_FRAME As Object
        Public f_RIGHT_FRAME As Object
        Public f_frameUtil As FrameUtil
        Public Const f_INCREMENT As String = "Inc: "

        Private Sub jfields_AngleIncrementInfo()
            Me.f_frameUtil = FrameUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal angleIncrement As Short)
            Me.jfields_AngleIncrementInfo()
        Me.f_angleIncrement = angleIncrement
        Dim angleFactory_ As AngleFactory = AngleFactory.getInstance()
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Me.f_DOWN_FRAME = smallIntegerSingletonFactory_.getAt(CInt(angleFactory_.f_DOWN.getValue()) \ CInt(Me.f_angleIncrement))
        Me.f_UP_FRAME = smallIntegerSingletonFactory_.getAt(CInt(angleFactory_.f_UP.getValue()))
        Me.f_LEFT_FRAME = smallIntegerSingletonFactory_.getAt(CInt(angleFactory_.f_LEFT.getValue()) \ CInt(Me.f_angleIncrement))
        Me.f_RIGHT_FRAME = smallIntegerSingletonFactory_.getAt(CInt(angleFactory_.f_RIGHT.getValue()) \ CInt(Me.f_angleIncrement))
        End Sub
    

        Public Overridable Overloads Function getFrameAngle(ByVal frame As Integer) As Integer
        Return Me.f_frameUtil.getFrameAngle(frame, CInt(Me.f_angleIncrement))
        End Function
    

        Public Overridable Overloads Function getAngleIncrement() As Short
        Return Me.f_angleIncrement
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(AngleIncrementInfo.f_INCREMENT).appendshort(Me.f_angleIncrement))
        End Function
    

        Public Overridable Overloads Function getClosestGeneralDirection(ByVal angle_ As Short) As Integer
        Dim closestDirection As Object = SmallIntegerSingletonFactory.getInstance().getAt(360)
        If (JR.intValue(Me.f_UP_FRAME) - CInt(angle_)) < (JR.intValue(closestDirection) - CInt(angle_)) Then
            closestDirection = Me.f_UP_FRAME
        End If
        If (JR.intValue(Me.f_DOWN_FRAME) - CInt(angle_)) < (JR.intValue(closestDirection) - CInt(angle_)) Then
            closestDirection = Me.f_DOWN_FRAME
        End If
        If (JR.intValue(Me.f_LEFT_FRAME) - CInt(angle_)) < (JR.intValue(closestDirection) - CInt(angle_)) Then
            closestDirection = Me.f_LEFT_FRAME
        End If
        If (JR.intValue(Me.f_RIGHT_FRAME) - CInt(angle_)) < (JR.intValue(closestDirection) - CInt(angle_)) Then
            closestDirection = Me.f_RIGHT_FRAME
        End If
        Return JR.intValue(closestDirection)
        End Function
    End Class

End Namespace

