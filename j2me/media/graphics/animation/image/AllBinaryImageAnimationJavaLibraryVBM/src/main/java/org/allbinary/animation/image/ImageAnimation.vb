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

    Public Class ImageAnimation
        Inherits IndexedAnimation
        Public f_image As Image
        Public f_anchor As Integer

        Private Sub jfields_ImageAnimation()
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
            Me.jfields_ImageAnimation()
        
        Me.f_image = image_
        End Sub
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return Me.getSize()
        End Function
    

        Public Overloads Overrides Sub nextFrame()
        End Sub
    

        Public Overloads Overrides Sub previousFrame()
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Return 0
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Return 1
        End Function
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        graphics_.drawImage(Me.f_image, x, y, Me.f_anchor)
        End Sub
    

        Public Overridable Overloads Function getImage() As Image
        Return Me.f_image
        End Function
    

        Public Overridable Overloads Sub close()
        DisposalUtil.getInstance().disposeImage(Me.f_image)
        End Sub
    

        Public Overridable Overloads Sub finalize()
        DisposalUtil.getInstance().disposeImage(Me.f_image)
        End Sub
    End Class

End Namespace

