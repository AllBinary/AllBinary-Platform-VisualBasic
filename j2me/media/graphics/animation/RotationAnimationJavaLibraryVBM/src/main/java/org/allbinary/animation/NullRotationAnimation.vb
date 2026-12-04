' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class NullRotationAnimation
        Inherits RotationAnimation
    

        Public Shared Overloads Function createTotalAngle(ByVal angleInfo_ As AngleInfo, ByVal totalAngle As Short, ByVal animationBehavior_ As AnimationBehavior) As NullRotationAnimation
        Return New NullRotationAnimation(angleInfo_, CircularIndexUtil.createInstance(CInt(totalAngle) \ CInt(angleInfo_.getAngleIncrementInfo().getAngleIncrement())), animationBehavior_)
        End Function
    

        Public Shared Overloads Function createQuarter(ByVal animationBehavior_ As AnimationBehavior) As NullRotationAnimation
        Return New NullRotationAnimation(AngleInfo.getInstance(AngleFactory.getInstance().f_QUARTER_TOTAL_ANGLE), CircularIndexUtil.createInstance(4), animationBehavior_)
        End Function
    

        Public Sub New(ByVal angleInfo_ As AngleInfo, ByVal circularIndexUtil_ As CircularIndexUtil, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(angleInfo_, circularIndexUtil_, animationBehavior_)
        
        End Sub
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return 0
        End Function
    End Class

End Namespace

