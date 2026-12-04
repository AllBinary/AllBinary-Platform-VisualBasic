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

    Public Class AdjustedImageArrayAnimation
        Inherits ImageArrayAnimation
        Public f_dx As Integer
        Public f_dy As Integer
    

        Public Sub New(ByVal imageArray As Image(), ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(imageArray, animationBehavior_)
        
        Me.init(dx, dy)
        End Sub
    

        Public Overridable Overloads Sub init(ByVal dx As Integer, ByVal dy As Integer)
        Me.setDx(dx)
        Me.setDy(dy)
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        MyBase.paintXY(graphics_, x + Me.f_dx, y + Me.f_dy)
        End Sub
    

        Public Overloads Overrides Sub setDx(ByVal dx As Integer)
        Me.f_dx = dx
        End Sub
    

        Public Overloads Overrides Function getDx() As Integer
        Return Me.f_dx
        End Function
    

        Public Overloads Overrides Sub setDy(ByVal dy As Integer)
        Me.f_dy = dy
        End Sub
    

        Public Overloads Overrides Function getDy() As Integer
        Return Me.f_dy
        End Function
    End Class

End Namespace

