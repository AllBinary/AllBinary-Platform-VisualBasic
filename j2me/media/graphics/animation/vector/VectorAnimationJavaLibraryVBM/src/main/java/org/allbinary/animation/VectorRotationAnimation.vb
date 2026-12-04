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

    Public Class VectorRotationAnimation
        Inherits VectorBaseRotationAnimation
    

        Public Sub New(ByVal currentPoints As Integer()()(), ByVal basicColor_ As BasicColor, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(AngleInfo.getInstance(CShort((CInt(AngleFactory.getInstance().f_TOTAL_ANGLE) \ currentPoints.Length))), currentPoints, basicColor_, animationBehavior_)
        
        Me.f_angleInfo.adjustAngle(Me.getFrame())
        End Sub
    

        Public Overloads Overrides Sub setFrameByDirection(ByVal direction_ As Direction)
        Dim angle_ As Angle = Me.f_directionUtil.getFrameAngle(direction_)
        Me.adjustFrameToAngle(angle_)
        End Sub
    

        Public Overloads Overrides Sub setFrameToAngle(ByVal angle_ As Angle)
        Me.adjustFrameToAngle(angle_)
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        MyBase.setFrame(index)
        Me.f_angleInfo.adjustAngle(Me.getFrame())
        End Sub
    

        Public Overloads Overrides Sub adjustFrame(ByVal newAngle As Short)
        Me.setFrame(Me.f_frameUtil.getFrameForAngle(newAngle, CInt(Me.f_angleInfo.getAngleIncrementInfo().getAngleIncrement())))
        End Sub
    

        Public Overloads Overrides Sub adjustFrameToAngle(ByVal newAngle As Angle)
        Me.adjustFrame(newAngle.getValue())
        End Sub
    End Class

End Namespace

