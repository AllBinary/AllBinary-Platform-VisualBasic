' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ARectangleFilledAnimation
        Inherits RectangleFilledAnimation
        Public f_x As Integer
        Public f_y As Integer
    

        Public Sub New()
            MyBase.New(0, 0, BasicColorFactory.getInstance().f_BLACK)
        
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal unusedX As Integer, ByVal unusedY As Integer)
        MyBase.paintXY(graphics_, Me.f_x, Me.f_y)
        End Sub
    End Class

End Namespace

