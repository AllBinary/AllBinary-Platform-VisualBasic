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

    Public Class PointsLayer
        Inherits AllBinaryLayer
        Public f_points As Integer
    

        Public Sub New(ByVal points As Integer)
            MyBase.New(StringUtil.getInstance().f_EMPTY_STRING, New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, 0, 0), ViewPosition.getInstanceD())
        
        Me.f_points = points
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub visit(ByVal scoreableInterface_ As ScoreableInterface)
        scoreableInterface_.addPoints(Me.f_points)
        End Sub
    End Class

End Namespace

