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

    Public Class RotationAnimation
        Inherits IndexedAnimation
        Implements RotationAnimationInterface
        Public f_frameUtil As FrameUtil
        Public f_directionUtil As DirectionUtil
        Public f_angleInfo As AngleInfo
        Public f_circularIndexUtil As CircularIndexUtil

        Private Sub jfields_RotationAnimation()
            Me.f_frameUtil = FrameUtil.getInstance()
            Me.f_directionUtil = DirectionUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal angleInfo_ As AngleInfo, ByVal circularIndexUtil_ As CircularIndexUtil, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
            Me.jfields_RotationAnimation()
        
        Me.f_angleInfo = angleInfo_
        Me.f_circularIndexUtil = circularIndexUtil_
        End Sub
    

        Public Overridable Overloads Sub nextRotationX()
        End Sub
    

        Public Overridable Overloads Sub previousRotationX()
        End Sub
    

        Public Overridable Overloads Sub nextRotation()
        Me.f_angleInfo.adjustAngle(Me.f_circularIndexUtil.[next]())
        End Sub
    

        Public Overridable Overloads Sub previousRotation()
        Me.f_angleInfo.adjustAngle(Me.f_circularIndexUtil.previous())
        End Sub
    

        Public Overridable Overloads Sub nextRotationZ()
        End Sub
    

        Public Overridable Overloads Sub previousRotationZ()
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        Me.f_circularIndexUtil.setIndex(index)
        Dim newFrame As Integer = Me.f_circularIndexUtil.getIndex()
        Me.f_angleInfo.adjustAngle(newFrame)
        End Sub
    

        Public Overridable Overloads Sub setFrameByDirection(ByVal direction_ As Direction)
        Dim angle_ As Angle = Me.f_directionUtil.getFrameAngle(direction_)
        Me.adjustFrameToAngle(angle_)
        End Sub
    

        Public Overridable Overloads Sub setFrameToAngle(ByVal angle_ As Angle)
        Me.adjustFrameToAngle(angle_)
        End Sub
    

        Public Overridable Overloads Sub adjustFrameToAngle(ByVal angle_ As Angle)
        Me.adjustFrame(angle_.getValue())
        End Sub
    

        Public Overridable Overloads Sub adjustFrame(ByVal angle_ As Short)
        Me.setFrame(Me.f_frameUtil.getFrameForAngle(angle_, CInt(Me.f_angleInfo.getAngleIncrementInfo().getAngleIncrement())))
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Return Me.f_circularIndexUtil.getIndex()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Return Me.f_circularIndexUtil.getSize()
        End Function
    

        Public Overridable Overloads Function getAngleInfoP() As AngleInfo
        Return Me.f_angleInfo
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(MyBase.ToString()).append("circularIndexUtil: ").append(JR.toString(Me.f_circularIndexUtil)).append("angleInfo: ").append(JR.toString(Me.f_angleInfo)))
        End Function

        Private Function jimpl_RotationAnimationInterface_getAngleInfoP_1() As AngleInfo Implements RotationAnimationInterface.getAngleInfoP
            Return Me.getAngleInfoP()
        End Function

        Private Sub jimpl_RotationAnimationInterface_nextRotation_2() Implements RotationAnimationInterface.nextRotation
            Me.nextRotation()
        End Sub

        Private Sub jimpl_RotationAnimationInterface_previousRotation_3() Implements RotationAnimationInterface.previousRotation
            Me.previousRotation()
        End Sub

        Private Sub jimpl_IndexedAnimationInterface_reset_1() Implements IndexedAnimationInterface.reset
            Me.reset()
        End Sub

        Private Sub jimpl_IndexedAnimationInterface_setFrame_2(ByVal jp0 As Integer) Implements IndexedAnimationInterface.setFrame
            Me.setFrame(jp0)
        End Sub

        Private Function jimpl_IndexedAnimationInterface_getFrame_3() As Integer Implements IndexedAnimationInterface.getFrame
            Return Me.getFrame()
        End Function

        Private Sub jimpl_DirectionalInterface_setFrameByDirection_1(ByVal jp0 As Direction) Implements DirectionalInterface.setFrameByDirection
            Me.setFrameByDirection(jp0)
        End Sub

        Private Sub jimpl_DirectionalInterface_setFrameToAngle_2(ByVal jp0 As Angle) Implements DirectionalInterface.setFrameToAngle
            Me.setFrameToAngle(jp0)
        End Sub

        Private Sub jimpl_DirectionalInterface_adjustFrameToAngle_3(ByVal jp0 As Angle) Implements DirectionalInterface.adjustFrameToAngle
            Me.adjustFrameToAngle(jp0)
        End Sub

        Private Sub jimpl_DirectionalInterface_adjustFrame_4(ByVal jp0 As Short) Implements DirectionalInterface.adjustFrame
            Me.adjustFrame(jp0)
        End Sub

        Private Function jimpl_SequentialAnimationInterface_getSize_1() As Integer Implements SequentialAnimationInterface.getSize
            Return Me.getSize()
        End Function

        Private Sub jimpl_SequentialAnimationInterface_previousFrame_2() Implements SequentialAnimationInterface.previousFrame
            Me.previousFrame()
        End Sub

        Private Sub jimpl_AnimationInterface_nextFrame_1() Implements AnimationInterface.nextFrame
            Me.nextFrame()
        End Sub

        Private Sub jimpl_AnimationInterface_paintThreedXYZ_2(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements AnimationInterface.paintThreedXYZ
            Me.paintThreedXYZ(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_SequenceInterface_setSequence_1(ByVal jp0 As Integer()) Implements SequenceInterface.setSequence
            Me.setSequence(jp0)
        End Sub

        Private Function jimpl_SequenceInterface_getSequence_2() As Integer() Implements SequenceInterface.getSequence
            Return Me.getSequence()
        End Function

        Private Sub jimpl_LocationPaintableInterface_paintXY_1(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements LocationPaintableInterface.paintXY
            Me.paintXY(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

