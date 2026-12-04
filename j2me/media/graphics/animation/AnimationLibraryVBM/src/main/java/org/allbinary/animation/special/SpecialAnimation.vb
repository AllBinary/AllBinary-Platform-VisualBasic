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

    Public Class SpecialAnimation
        Inherits IndexedAnimation
        Implements SpecialAnimationInterface
        Public Shared f_NULL_SPECIAL_ANIMATION As SpecialAnimation

        Shared Sub New()
            SpecialAnimation.f_NULL_SPECIAL_ANIMATION = New SpecialAnimation(New IndexedAnimationBehavior(1, 250))
        End Sub
    

        Public Shared Overloads Function getInstance() As SpecialAnimation
        Return SpecialAnimation.f_NULL_SPECIAL_ANIMATION
        End Function
    

        Public Sub New(ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
        
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        Dim indexedAnimationBehavior_ As IndexedAnimationBehavior = (CType(Me.f_animationBehaviorP, IndexedAnimationBehavior))
        indexedAnimationBehavior_.f_loopIndex += 1
        End Sub
    

        Public Overridable Overloads Sub setLastFrame()
        End Sub
    

        Public Overridable Overloads Function isComplete() As Boolean
        Return False
        End Function
    

        Public Overridable Overloads Sub open()
        End Sub
    

        Public Overridable Overloads Sub close()
        End Sub
    

        Public Overridable Overloads Sub process()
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

