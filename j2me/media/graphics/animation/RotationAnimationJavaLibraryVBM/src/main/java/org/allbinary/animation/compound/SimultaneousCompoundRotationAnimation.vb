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

    Public Class SimultaneousCompoundRotationAnimation
        Inherits RotationAnimation
        Public f_animationInterfaceArray As RotationAnimation()
    

        Public Sub New(ByVal animationInterfaceArray As RotationAnimation(), ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(AngleInfo.getInstance(AngleFactory.getInstance().f_QUARTER_TOTAL_ANGLE), CircularIndexUtil.createInstance(4), animationBehavior_)
        
        Me.f_animationInterfaceArray = animationInterfaceArray
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal frameIndex As Integer)
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).setFrame(frameIndex)
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Return Me.f_animationInterfaceArray(0).getFrame()
        End Function
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return Me.f_animationInterfaceArray(0).getAnimationSize()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Return Me.f_animationInterfaceArray(0).getSize()
        End Function
    

        Public Overloads Overrides Sub previousFrame()
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).previousFrame()
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).nextFrame()
        jcontinue3:
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overloads Overrides Sub previousRotation()
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).previousRotation()
        jcontinue4:
        Loop
        End If
        jbreak4:
        End Sub
    

        Public Overloads Overrides Sub nextRotation()
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).nextRotation()
        jcontinue5:
        Loop
        End If
        jbreak5:
        End Sub
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).paintXY(graphics_, x, y)
        jcontinue6:
        Loop
        End If
        jbreak6:
        End Sub
    

        Public Overloads Overrides Sub paintThreedXYZ(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).paintThreedXYZ(graphics_, x, y, z)
        jcontinue7:
        Loop
        End If
        jbreak7:
        End Sub
    

        Public Overloads Overrides Sub setFrameByDirection(ByVal direction_ As Direction)
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).setFrameByDirection(direction_)
        jcontinue8:
        Loop
        End If
        jbreak8:
        End Sub
    

        Public Overloads Overrides Sub setFrameToAngle(ByVal angle_ As Angle)
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).setFrameToAngle(angle_)
        jcontinue9:
        Loop
        End If
        jbreak9:
        End Sub
    

        Public Overloads Overrides Sub adjustFrameToAngle(ByVal newAngle As Angle)
        Me.adjustFrame(newAngle.getValue())
        End Sub
    

        Public Overloads Overrides Sub adjustFrame(ByVal angle_ As Short)
        If True Then
        Dim index As Integer = Me.f_animationInterfaceArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationInterfaceArray(index).adjustFrame(angle_)
        jcontinue10:
        Loop
        End If
        jbreak10:
        End Sub
    

        Public Overloads Overrides Function getAngleInfoP() As AngleInfo
        Return Me.f_animationInterfaceArray(0).getAngleInfoP()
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
        jcontinue11:
        Loop
        End If
        jbreak11:
        End Sub
    End Class

End Namespace

