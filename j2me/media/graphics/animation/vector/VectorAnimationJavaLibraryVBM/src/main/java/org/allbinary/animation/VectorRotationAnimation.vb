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
    

        Public Sub New(ByVal currentPoints As Integer()()(), ByVal basicColor As BasicColor, ByVal animationBehavior As AnimationBehavior)
            MyBase.New(AngleInfo.getInstance(CShort((CInt(AngleFactory.getInstance().f_TOTAL_ANGLE) \ currentPoints.Length))), currentPoints, basicColor, animationBehavior)
        
        Me.f_angleInfo.adjustAngle(Me.getFrame())
        End Sub
    

        Public Overloads Overrides Sub setFrameByDirection(ByVal direction As Direction)
        Dim angle As Angle = Me.f_directionUtil.getFrameAngle(direction)
        Me.adjustFrameToAngle(angle)
        End Sub
    

        Public Overloads Overrides Sub setFrameToAngle(ByVal angle As Angle)
        Me.adjustFrameToAngle(angle)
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

