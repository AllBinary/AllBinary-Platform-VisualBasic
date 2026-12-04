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

    Public Class ImageArrayAnimation
        Inherits IndexedAnimation
        Public f_imageArray As Image()
        Public f_totalFrames As Integer
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_anchor As Integer

        Private Sub jfields_ImageArrayAnimation()
            Me.f_imageArray = NullImage.f_NULL_IMAGE_ARRAY
            Me.f_circularIndexUtil = CircularIndexUtil.f_NULL_CIRCULAR_INDEX_UTIL
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal imageArray As Image(), ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
            Me.jfields_ImageArrayAnimation()
        
        Me.setImageArray(imageArray)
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
    

        Public Overridable Overloads Function getImage(ByVal index As Integer) As Image
        Return Me.f_imageArray(index)
        End Function
    

        Public Overridable Overloads Function getImageArray() As Image()
        Return Me.f_imageArray
        End Function
    

        Public Overridable Overloads Sub setImageArray(ByVal imageArray As Image())
        Me.f_imageArray = imageArray
        Me.f_totalFrames = imageArray.Length
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(Me.f_totalFrames)
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        graphics_.drawImage(Me.f_imageArray(Me.f_circularIndexUtil.getIndex()), x, y, Me.f_anchor)
        End Sub
    End Class

End Namespace

