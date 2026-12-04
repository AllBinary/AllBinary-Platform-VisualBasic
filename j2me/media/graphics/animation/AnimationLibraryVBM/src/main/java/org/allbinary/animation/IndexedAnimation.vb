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

    Public Class IndexedAnimation
        Inherits Animation
        Implements IndexedAnimationInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_animationBehaviorP As AnimationBehavior

        Private Sub jfields_IndexedAnimation()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal animationBehavior_ As AnimationBehavior)
            Me.jfields_IndexedAnimation()
        Me.f_animationBehaviorP = animationBehavior_
        End Sub
    

        Public Overridable Overloads Function getAnimationBehavior() As AnimationBehavior
        Return Me.f_animationBehaviorP
        End Function
    

        Public Overridable Overloads Sub reset()
        Me.f_animationBehaviorP.reset()
        Me.setFrame(0)
        End Sub
    

        Public Overridable Overloads Sub setFrame(ByVal index As Integer)
        End Sub
    

        Public Overridable Overloads Function getFrame() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getAnimationSize() As Integer
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Function getSize() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Sub previousFrame()
        End Sub
    

        Public Overridable Overloads Function isLastFrame() As Boolean
        If Me.getFrame() = (Me.getSize() - 1) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overridable Overloads Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overridable Overloads Sub setState(ByVal indexedAnimation_ As IndexedAnimation)
        Me.setFrame(indexedAnimation_.getFrame())
        Me.setDx(indexedAnimation_.getDx())
        Me.setDy(indexedAnimation_.getDy())
        End Sub
    

        Public Overridable Overloads Function getWidth() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function getHeight() As Integer
        Return 0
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

