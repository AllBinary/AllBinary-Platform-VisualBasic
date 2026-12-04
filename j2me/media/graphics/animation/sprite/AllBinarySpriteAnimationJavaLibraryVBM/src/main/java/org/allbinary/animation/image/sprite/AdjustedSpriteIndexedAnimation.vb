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

    Public Class AdjustedSpriteIndexedAnimation
        Inherits SpriteIndexedAnimation
        Public f_dx As Integer
        Public f_dy As Integer
    

        Public Sub New(ByVal sprite_ As Sprite, ByVal image_ As Image, ByVal basicColorArray As BasicColor(), ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(sprite_, image_, basicColorArray, animationBehavior_)
        
        Me.f_dx = dx
        Me.f_dy = dy
        End Sub
    

        Public Overloads Overrides Sub paintFrame(ByVal graphics_ As Graphics, ByVal frame As Integer, ByVal x As Integer, ByVal y As Integer)
        Me.setFrame(frame)
        Me.f_sprite.setPosition(x + Me.f_dx, y + Me.f_dy)
        MyBase.paint(graphics_)
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal g As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_sprite.setPosition(x + Me.f_dx, y + Me.f_dy)
        MyBase.paint(g)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal g As Graphics)
        Me.f_sprite.setPosition(Me.f_dx, Me.f_dy)
        MyBase.paint(g)
        End Sub
    End Class

End Namespace

