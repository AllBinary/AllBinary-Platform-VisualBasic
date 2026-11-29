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

    Public Class ColorLessVectorAnimation
        Inherits VectorAnimation
    

        Public Sub New(ByVal currentPoints As Integer()()(), ByVal animationBehavior As AnimationBehavior)
            MyBase.New(currentPoints, BasicColorFactory.getInstance().f_WHITE, animationBehavior)
        
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.paintVectors(graphics, x, y)
        End Sub
    End Class

End Namespace

