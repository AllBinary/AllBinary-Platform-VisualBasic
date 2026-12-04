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

    Public Class ImageArrayBaseRotationAnimation
        Inherits RotationAnimation
        Public f_imageModifierUtil As ImageModifierUtil
        Public f_originalImageArray As Image()
        Public f_imageArray As Image()
        Public f_currentImage As Image
        Public f_totalFrames As Integer
        Public f_anchor As Integer

        Private Sub jfields_ImageArrayBaseRotationAnimation()
            Me.f_imageModifierUtil = ImageModifierUtil.getInstanceOrCreate()
            Me.f_imageArray = NullImage.f_NULL_IMAGE_ARRAY
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal originalImageArray As Image(), ByVal angleInfo_ As AngleInfo, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(angleInfo_, CircularIndexUtil.createInstance(360 \ CInt(angleInfo_.getAngleIncrementInfo().getAngleIncrement())), animationBehavior_)
            Me.jfields_ImageArrayBaseRotationAnimation()
        
        Me.f_originalImageArray = originalImageArray
        Me.setImageArray(Me.f_imageModifierUtil.getImageArray(originalImageArray))
        Me.f_currentImage = Me.f_imageArray(Me.f_circularIndexUtil.getIndex())
        End Sub
    

        Public Overloads Overrides Function getAnimationSize() As Integer
        Return Me.getSize()
        End Function
    

        Public Overloads Overrides Sub setAlpha(ByVal alpha As Integer)
        If Me.f_alphaP <> alpha Then
            MyBase.setAlpha(alpha)
            Me.f_imageModifierUtil.reset()
            Dim index As Integer = Me.f_circularIndexUtil.getIndex()
            Me.f_imageModifierUtil.setAlpha(Me.f_originalImageArray(index), Me.f_imageArray(index), index, Me.f_alphaP)
        End If
        End Sub
    

        Public Overloads Overrides Sub nextRotation()
        MyBase.nextRotation()
        Dim index As Integer = Me.f_circularIndexUtil.getIndex()
        Me.f_imageModifierUtil.setAlpha(Me.f_originalImageArray(index), Me.f_imageArray(index), index, Me.f_alphaP)
        Me.f_currentImage = Me.f_imageArray(index)
        End Sub
    

        Public Overloads Overrides Sub previousRotation()
        MyBase.previousRotation()
        Dim index As Integer = Me.f_circularIndexUtil.getIndex()
        Me.f_imageModifierUtil.setAlpha(Me.f_originalImageArray(index), Me.f_imageArray(index), index, Me.f_alphaP)
        Me.f_currentImage = Me.f_imageArray(index)
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index2 As Integer)
        MyBase.setFrame(index2)
        Dim index As Integer = Me.f_circularIndexUtil.getIndex()
        Me.f_imageModifierUtil.setAlpha(Me.f_originalImageArray(index), Me.f_imageArray(index), index, Me.f_alphaP)
        Me.f_currentImage = Me.f_imageArray(index)
        End Sub
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overridable Overloads Sub setImageArray(ByVal imageArray As Image())
        Me.f_imageArray = imageArray
        Me.f_totalFrames = imageArray.Length
        Me.f_circularIndexUtil = CircularIndexUtil.createInstance(Me.f_totalFrames)
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        graphics_.drawImage(Me.f_currentImage, x, y, Me.f_anchor)
        End Sub
    

        Public Overridable Overloads Sub close()
        Dim disposalUtil_ As DisposalUtil = DisposalUtil.getInstance()
        Dim size2 As Integer = Me.f_imageArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            disposalUtil_.disposeImage(Me.f_imageArray(index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim size As Integer = Me.f_originalImageArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            disposalUtil_.disposeImage(Me.f_originalImageArray(index))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        disposalUtil_.disposeImage(Me.f_currentImage)
        End Sub
    

        Public Overridable Overloads Sub finalize()
        Dim disposalUtil_ As DisposalUtil = DisposalUtil.getInstance()
        Dim size2 As Integer = Me.f_imageArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size2
            disposalUtil_.disposeImage(Me.f_imageArray(index))
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Dim size As Integer = Me.f_originalImageArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            disposalUtil_.disposeImage(Me.f_originalImageArray(index))
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        disposalUtil_.disposeImage(Me.f_currentImage)
        End Sub
    End Class

End Namespace

