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

    Public Class BottomToTopImageAnimation
        Inherits ImageSegmentAnimation
        Public f_startHeight As Integer
        Public f_currentHeight As Integer
        Public f_anchor As Integer

        Private Sub jfields_BottomToTopImageAnimation()
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(image_, PrimitiveIntUtil.getArrayInstance(), animationBehavior_)
            Me.jfields_BottomToTopImageAnimation()
        
        Me.setFrame(Me.getSize() - 1)
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        MyBase.previousFrame()
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub previousFrame()
        MyBase.nextFrame()
        Me.update()
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        MyBase.setFrame(index)
        Me.update()
        End Sub
    

        Public Overloads Sub update()
        Me.f_startHeight = (Me.getDrawHeight() * Me.getFrame()) \ Me.getSize()
        Me.f_currentHeight = Me.getDrawHeight() - Me.f_startHeight
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        graphics_.drawRegion(Me.getImage(), Me.getStartX(), Me.f_startHeight, Me.getDrawWidth(), Me.f_currentHeight, Sprite.f_TRANS_NONE, x, y + Me.f_startHeight, Me.f_anchor)
        End Sub
    End Class

End Namespace

