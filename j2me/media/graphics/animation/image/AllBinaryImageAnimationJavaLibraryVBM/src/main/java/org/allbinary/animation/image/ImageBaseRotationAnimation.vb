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

    Public Class ImageBaseRotationAnimation
        Inherits RotationAnimation
        Public f_image As Image
        Public f_anchor As Integer

        Private Sub jfields_ImageBaseRotationAnimation()
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal angleInfo_ As AngleInfo, ByVal totalAngle As Short, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(angleInfo_, CircularIndexUtil.createInstance(CInt(totalAngle) \ CInt(angleInfo_.getAngleIncrementInfo().getAngleIncrement())), animationBehavior_)
            Me.jfields_ImageBaseRotationAnimation()
        
        Me.f_image = image_
        End Sub
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return Me.getSize()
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
    

        Public Overloads Overrides Function getWidth() As Integer
        Return Me.f_image.getWidth()
        End Function
    

        Public Overloads Overrides Function getHeight() As Integer
        Return Me.f_image.getHeight()
        End Function
    

        Public Overridable Overloads Sub close()
        DisposalUtil.getInstance().disposeImage(Me.f_image)
        End Sub
    

        Public Overridable Overloads Sub finalize()
        DisposalUtil.getInstance().disposeImage(Me.f_image)
        End Sub
    End Class

End Namespace

