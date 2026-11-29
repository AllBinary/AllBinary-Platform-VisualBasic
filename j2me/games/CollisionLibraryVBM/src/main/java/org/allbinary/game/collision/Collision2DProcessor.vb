' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class Collision2DProcessor
        Inherits CollisionProcessor

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Function isCollision(ByVal myLayer As AllBinaryLayer, ByVal myLayer2 As AllBinaryLayer) As Boolean
        If (((myLayer2.getXP() >= myLayer.getX2()) OrElse (myLayer2.getYP() >= myLayer.getY2())) OrElse (myLayer2.getX2() <= myLayer.getXP())) OrElse (myLayer2.getY2() <= myLayer.getYP()) Then
            Return False
        Else
            Return True
        End If
        End Function
    End Class

End Namespace

