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

    Public Class TopToBottomImageAnimation
        Inherits ImageSegmentAnimation
        Public f_currentHeight As Integer
        Public f_anchor As Integer

        Private Sub jfields_TopToBottomImageAnimation()
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal sequenceArray As Integer(), ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(image_, sequenceArray, animationBehavior_)
            Me.jfields_TopToBottomImageAnimation()
        
        Me.f_currentHeight = 0
        If Me.getSequence()(0) = (-1) Then
            Me.setFrame(Me.getSize() - 1)
        End If
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        If Me.getSequence()(0) = (-1) Then
            MyBase.previousFrame()
        Else
            MyBase.nextFrame()
        End If
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub previousFrame()
        If Me.getSequence()(0) = (-1) Then
            MyBase.nextFrame()
        Else
            MyBase.previousFrame()
        End If
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        MyBase.setFrame(index)
        Me.update()
        End Sub
    

        Public Overloads Sub update()
        Me.f_currentHeight = (Me.getDrawHeight() * Me.getFrame()) \ Me.getSize()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        graphics_.drawRegion(Me.getImage(), Me.getStartX(), Me.getStartY(), Me.getDrawWidth(), Me.f_currentHeight, Sprite.f_TRANS_NONE, x, y, Me.f_anchor)
        End Sub
    End Class

End Namespace

