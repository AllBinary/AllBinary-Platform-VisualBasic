' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class NullRotationAnimation
        Inherits RotationAnimation
    

        Public Shared Overloads Function createTotalAngle(ByVal angleInfo As AngleInfo, ByVal totalAngle As Short, ByVal animationBehavior As AnimationBehavior) As NullRotationAnimation
        Return New NullRotationAnimation(angleInfo, CircularIndexUtil.createInstance(CInt(totalAngle) \ CInt(angleInfo.getAngleIncrementInfo().getAngleIncrement())), animationBehavior)
        End Function
    

        Public Shared Overloads Function createQuarter(ByVal animationBehavior As AnimationBehavior) As NullRotationAnimation
        Return New NullRotationAnimation(AngleInfo.getInstance(AngleFactory.getInstance().f_QUARTER_TOTAL_ANGLE), CircularIndexUtil.createInstance(4), animationBehavior)
        End Function
    

        Public Sub New(ByVal angleInfo As AngleInfo, ByVal circularIndexUtil As CircularIndexUtil, ByVal animationBehavior As AnimationBehavior)
            MyBase.New(angleInfo, circularIndexUtil, animationBehavior)
        
        End Sub
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return 0
        End Function
    End Class

End Namespace

