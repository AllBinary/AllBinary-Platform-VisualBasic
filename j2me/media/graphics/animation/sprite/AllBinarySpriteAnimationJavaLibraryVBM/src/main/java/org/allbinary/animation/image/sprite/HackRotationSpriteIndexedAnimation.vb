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

    Public Class HackRotationSpriteIndexedAnimation
        Inherits RotationAnimation
        Public f_sprite As Sprite
        Public f_image As Image
    

        Public Sub New(ByVal sprite_ As Sprite, ByVal image_ As Image, ByVal angleInfo_ As AngleInfo, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(angleInfo_, CircularIndexUtil.createInstance(360 \ CInt(angleInfo_.getAngleIncrementInfo().getAngleIncrement())), animationBehavior_)
        
        Me.f_sprite = sprite_
        Me.f_image = image_
        End Sub
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return Me.getSize()
        End Function
    

        Public Overridable Overloads Sub paintFrame(ByVal g As Graphics, ByVal frame As Integer, ByVal x As Integer, ByVal y As Integer)
        Me.setFrame(frame)
        Me.paintXY(g, x, y)
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal g As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_sprite.setPosition(x, y)
        Me.paint(g)
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal g As Graphics)
        Me.f_sprite.paint(g)
        End Sub
    

        Public Overloads Overrides Sub nextRotation()
        Me.f_sprite.nextFrame()
        End Sub
    

        Public Overloads Overrides Sub previousRotation()
        Me.f_sprite.prevFrame()
        End Sub
    

        Public Overloads Overrides Function getSize() As Integer
        Return Me.f_sprite.getRawFrameCount()
        End Function
    

        Public Overloads Overrides Sub setFrame(ByVal frame As Integer)
        Me.f_sprite.setFrame(frame)
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Return Me.f_sprite.getFrame()
        End Function
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    End Class

End Namespace

