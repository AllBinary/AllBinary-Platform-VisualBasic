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

    Public Class RightToLeftImageAnimation
        Inherits ImageSegmentAnimation
        Public f_startWidth As Integer
        Public f_currentWidth As Integer
        Public f_anchor As Integer

        Private Sub jfields_RightToLeftImageAnimation()
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(image_, PrimitiveIntUtil.getArrayInstance(), animationBehavior_)
            Me.jfields_RightToLeftImageAnimation()
        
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
        Me.f_startWidth = (Me.getDrawWidth() * Me.getFrame()) \ Me.getSize()
        Me.f_currentWidth = Me.getDrawWidth() - Me.f_startWidth
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        graphics_.drawRegion(Me.getImage(), Me.f_startWidth, Me.getStartY(), Me.f_currentWidth, Me.getDrawHeight(), Sprite.f_TRANS_NONE, x + Me.f_startWidth, y, Me.f_anchor)
        End Sub
    End Class

End Namespace

