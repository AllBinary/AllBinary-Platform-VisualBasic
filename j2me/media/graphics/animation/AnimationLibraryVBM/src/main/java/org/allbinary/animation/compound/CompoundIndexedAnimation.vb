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

    Public Class CompoundIndexedAnimation
        Inherits IndexedAnimation
        Implements CompoundAnimationInterface
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_animationInterfaceArray As Animation()
    

        Public Sub New(ByVal animationInterfaceArray As Animation(), ByVal animationBehavior As AnimationBehavior)
            MyBase.New(animationBehavior)
        
        Me.f_animationInterfaceArray = animationInterfaceArray
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(Me.f_animationInterfaceArray.Length)
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        Dim indexedAnimation As IndexedAnimation = CType(Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()), IndexedAnimation)
        indexedAnimation.setFrame(index)
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Dim indexedAnimation As IndexedAnimation = CType(Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()), IndexedAnimation)
        Return indexedAnimation.getFrame()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Dim indexedAnimation As IndexedAnimation = CType(Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()), IndexedAnimation)
        Return indexedAnimation.getSize()
        End Function
    

        Public Overloads Overrides Sub previousFrame()
        Dim indexedAnimation As IndexedAnimation = CType(Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()), IndexedAnimation)
        indexedAnimation.previousFrame()
        End Sub
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overloads Overrides Sub nextFrame()
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).nextFrame()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).paintXY(graphics, x, y)
        End Sub
    

        Public Overloads Overrides Sub paintThreedXYZ(ByVal graphics As Graphics, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).paintThreedXYZ(graphics, x, y, z)
        End Sub
    

        Public Overridable Overloads Function getCurrentAnimation() As IndexedAnimation
        Return CType(Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()), IndexedAnimation)
        End Function
    

        Public Overridable Overloads Sub nextAnimation()
        Dim frame As Integer = Me.getFrame()
        Me.f_circularIndexUtil.[next]()
        Me.setFrame(frame)
        End Sub
    

        Public Overridable Overloads Sub previousAnimation()
        Dim frame As Integer = Me.getFrame()
        Me.f_circularIndexUtil.previous()
        Me.setFrame(frame)
        End Sub
    

        Public Overridable Overloads Sub setAnimation(ByVal index As Integer)
        Dim frame As Integer = Me.getFrame()
        Me.f_circularIndexUtil.setIndex(index)
        Me.setFrame(frame)
        End Sub
    

        Public Overridable Overloads Function getAnimationInterfaceArray() As Animation()
        Return Me.f_animationInterfaceArray
        End Function
    

        Public Overridable Overloads Sub setAnimationInterfaceArray(ByVal animationInterfaceArray As Animation())
        Me.f_animationInterfaceArray = animationInterfaceArray
        End Sub
    

        Public Overloads Overrides Sub [set](ByVal gl As GL)
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).[set](gl)
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub

        Private Sub jimpl_CompoundAnimationInterface_nextAnimation_1() Implements CompoundAnimationInterface.nextAnimation
            Me.nextAnimation()
        End Sub

        Private Sub jimpl_CompoundAnimationInterface_previousAnimation_2() Implements CompoundAnimationInterface.previousAnimation
            Me.previousAnimation()
        End Sub

        Private Sub jimpl_CompoundAnimationInterface_setAnimation_3(ByVal jp0 As Integer) Implements CompoundAnimationInterface.setAnimation
            Me.setAnimation(jp0)
        End Sub

        Private Function jimpl_CompoundAnimationInterface_getCurrentAnimation_4() As IndexedAnimation Implements CompoundAnimationInterface.getCurrentAnimation
            Return Me.getCurrentAnimation()
        End Function

        Private Sub jimpl_AnimationInterface_nextFrame_1() Implements AnimationInterface.nextFrame
            Me.nextFrame()
        End Sub

        Private Sub jimpl_AnimationInterface_paintThreedXYZ_2(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements AnimationInterface.paintThreedXYZ
            Me.paintThreedXYZ(jp0, jp1, jp2, jp3)
        End Sub

        Private Sub jimpl_LocationPaintableInterface_paintXY_1(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements LocationPaintableInterface.paintXY
            Me.paintXY(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

