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

    Public Class AutoCompoundRotationAnimation
        Inherits RotationAnimation
        Implements CompoundAnimationInterface
        Public f_animationInterfaceArray As RotationAnimation()
    

        Public Sub New(ByVal animationInterfaceArray As RotationAnimation(), ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(AngleInfo.getInstance(AngleFactory.getInstance().f_QUARTER_TOTAL_ANGLE), CircularIndexUtil.createInstance(4), animationBehavior_)
        
        Me.f_animationInterfaceArray = animationInterfaceArray
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(Me.f_animationInterfaceArray.Length)
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).setFrame(index)
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Return Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).getFrame()
        End Function
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).getAnimationSize()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Return Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).getSize()
        End Function
    

        Public Overloads Overrides Sub previousFrame()
        Me.f_circularIndexUtil.previous()
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).previousFrame()
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        Me.f_circularIndexUtil.[next]()
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).nextFrame()
        End Sub
    

        Public Overloads Overrides Sub previousRotation()
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).previousRotation()
        End Sub
    

        Public Overloads Overrides Sub nextRotation()
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).nextRotation()
        End Sub
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).paintXY(graphics_, x, y)
        End Sub
    

        Public Overloads Overrides Sub paintThreedXYZ(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).paintThreedXYZ(graphics_, x, y, z)
        End Sub
    

        Public Overridable Overloads Function getCurrentAnimation() As IndexedAnimation
        Return Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex())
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
    

        Public Overloads Overrides Sub setFrameByDirection(ByVal direction_ As Direction)
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).setFrameByDirection(direction_)
        End Sub
    

        Public Overloads Overrides Sub setFrameToAngle(ByVal angle_ As Angle)
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).setFrameToAngle(angle_)
        End Sub
    

        Public Overloads Overrides Sub adjustFrameToAngle(ByVal newAngle As Angle)
        Me.adjustFrame(newAngle.getValue())
        End Sub
    

        Public Overloads Overrides Sub adjustFrame(ByVal angle_ As Short)
        Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).adjustFrame(angle_)
        End Sub
    

        Public Overloads Overrides Function getAngleInfoP() As AngleInfo
        Return Me.f_animationInterfaceArray(Me.f_circularIndexUtil.getIndex()).getAngleInfoP()
        End Function
    

        Public Overridable Overloads Function getAnimationInterfaceArray() As RotationAnimation()
        Return Me.f_animationInterfaceArray
        End Function
    

        Public Overridable Overloads Sub setAnimationInterfaceArray(ByVal animationInterfaceArray As RotationAnimation())
        Me.f_animationInterfaceArray = animationInterfaceArray
        End Sub
    

        Public Overloads Overrides Sub [set](ByVal gl_ As GL)
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).[set](gl_)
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

