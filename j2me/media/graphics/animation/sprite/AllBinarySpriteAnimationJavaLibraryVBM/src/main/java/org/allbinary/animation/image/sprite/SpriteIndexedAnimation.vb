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

    Public Class SpriteIndexedAnimation
        Inherits IndexedAnimation
        Implements ColorCompositeInterface
        Public f_sprite As Sprite
        Public f_image As Image
        Public f_basicColorArray As BasicColor()
    

        Public Sub New(ByVal sprite_ As Sprite, ByVal image_ As Image, ByVal basicColorArray As BasicColor(), ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
        
        Me.f_sprite = sprite_
        Me.f_image = image_
        Me.f_basicColorArray = basicColorArray
        If (Me.f_basicColorArray.Length <> 0) AndAlso (Me.getSize() <> Me.f_basicColorArray.Length) Then
            Throw JR.toThrow(New JException(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_TOTAL_LABEL).appendint(Me.getSize()).append("!=").appendint(Me.f_basicColorArray.Length))))
        End If
        End Sub
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return Me.getSize()
        End Function
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_basicColorArray.Length
            If JR.same(basicColor_, Me.f_basicColorArray(index)) Then
                Me.setFrame(index)
                GoTo jbreak1
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overloads Overrides Function getBasicColorP() As BasicColor
        If Me.f_basicColorArray.Length < Me.getFrame() Then
            Return Me.f_basicColorArray(Me.getFrame())
        Else
            Return BasicColorFactory.getInstance().f_WHITE
        End If
        End Function
    

        Public Overridable Overloads Sub paintFrame(ByVal graphics_ As Graphics, ByVal frame As Integer, ByVal x As Integer, ByVal y As Integer)
        Me.setFrame(frame)
        Me.f_sprite.setPosition(x, y)
        Me.f_sprite.paint(graphics_)
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_sprite.setPosition(x, y)
        Me.f_sprite.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics)
        Me.f_sprite.paint(graphics_)
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        Me.f_sprite.nextFrame()
        End Sub
    

        Public Overloads Overrides Sub previousFrame()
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
    

        Public Overloads Overrides Function isLastFrame() As Boolean
        If Me.f_sprite.getFrame() = (Me.getSize() - 1) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function getLastFrame() As Integer
        Return Me.getSize()
        End Function
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overridable Overloads Sub close()
        End Sub
    

        Public Overridable Overloads Sub finalize()
        End Sub

        Private Function jimpl_ColorCompositeInterface_getBasicColorP_1() As BasicColor Implements ColorCompositeInterface.getBasicColorP
            Return Me.getBasicColorP()
        End Function

        Private Sub jimpl_BasicColorCompositeSetterInterface_setBasicColorP_1(ByVal jp0 As BasicColor) Implements BasicColorCompositeSetterInterface.setBasicColorP
            Me.setBasicColorP(jp0)
        End Sub
    End Class

End Namespace

