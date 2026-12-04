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

    Public Class TweenedImageAnimation
        Inherits IndexedAnimation
        Public f_image As Image
        Public f_dx As Integer
        Public f_dy As Integer
        Public f_totalFrames As Integer
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_anchor As Integer

        Private Sub jfields_TweenedImageAnimation()
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal totalFrames As Integer, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
            Me.jfields_TweenedImageAnimation()
        
        Me.f_image = image_
        Me.f_dx = dx
        Me.f_dy = dy
        Me.f_totalFrames = totalFrames
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(Me.f_totalFrames)
        End Sub
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return Me.getSize()
        End Function
    

        Public Overloads Overrides Sub nextFrame()
        Me.f_circularIndexUtil.[next]()
        End Sub
    

        Public Overloads Overrides Sub previousFrame()
        Me.f_circularIndexUtil.previous()
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        Me.f_circularIndexUtil.setIndex(index)
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Return Me.f_circularIndexUtil.getIndex()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Return Me.f_totalFrames
        End Function
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Dim frame As Integer = Me.getFrame()
        Dim currentX As Integer = Me.f_dx * frame
        Dim currentY As Integer = Me.f_dy * frame
        graphics_.drawImage(Me.f_image, x + currentX, y + currentY, Me.f_anchor)
        End Sub
    

        Public Overridable Overloads Sub close()
        DisposalUtil.getInstance().disposeImage(Me.f_image)
        End Sub
    

        Public Overridable Overloads Sub finalize()
        DisposalUtil.getInstance().disposeImage(Me.f_image)
        End Sub
    End Class

End Namespace

