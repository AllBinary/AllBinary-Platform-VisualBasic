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

    Public Class ImageArraySpecialAnimation
        Inherits ImageArrayAnimation
        Implements SpecialAnimationInterface
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_loopCount As Integer
        Public f_loopCountTotal As Integer

        Private Sub jfields_ImageArraySpecialAnimation()
            Me.f_timeDelayHelper = New TimeDelayHelper(270)
            Me.f_loopCount = 0
            Me.f_loopCountTotal = 1
        End Sub
    

        Public Sub New(ByVal imageArray As Image(), ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(imageArray, animationBehavior_)
            Me.jfields_ImageArraySpecialAnimation()
        
        Me.reset()
        End Sub
    

        Public Overridable Overloads Function getLoopCount() As Integer
        Return Me.f_loopCount
        End Function
    

        Public Overridable Overloads Sub setLastFrame()
        Me.f_circularIndexUtil.setIndex(Me.f_circularIndexUtil.getSize() - 1)
        End Sub
    

        Public Overloads Overrides Sub reset()
        Me.setFrame(Me.getSize() - 1)
        Me.f_loopCount = 0
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        If Me.getFrame() > 0 Then
            If Me.f_timeDelayHelper.isTime(GameTickTimeDelayHelperFactory.getInstance().f_startTime) Then
                Me.previousFrame()
                If Me.getFrame() = 0 Then
                    Me.f_loopCount += 1
                End If
            End If
        End If
        End Sub
    

        Public Overridable Overloads Function isComplete() As Boolean
        If (Me.f_loopCount < Me.f_loopCountTotal) OrElse (Me.getFrame() <> 0) Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        x = DisplayInfoSingleton.getInstance().getLastHalfWidth() - (Me.getImage(Me.f_circularIndexUtil.getIndex()).getWidth() >> 1)
        y = 5
        MyBase.paintXY(graphics_, x, y)
        End Sub

        Private Sub jimpl_SpecialAnimationInterface_setLastFrame_1() Implements SpecialAnimationInterface.setLastFrame
            Me.setLastFrame()
        End Sub

        Private Function jimpl_SpecialAnimationInterface_isComplete_2() As Boolean Implements SpecialAnimationInterface.isComplete
            Return Me.isComplete()
        End Function

        Private Sub jimpl_IndexedAnimationInterface_reset_1() Implements IndexedAnimationInterface.reset
            Me.reset()
        End Sub

        Private Sub jimpl_IndexedAnimationInterface_setFrame_2(ByVal jp0 As Integer) Implements IndexedAnimationInterface.setFrame
            Me.setFrame(jp0)
        End Sub

        Private Function jimpl_IndexedAnimationInterface_getFrame_3() As Integer Implements IndexedAnimationInterface.getFrame
            Return Me.getFrame()
        End Function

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

