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

    Public Class AllBinaryFlickerAndroidImageRotationAnimation
        Inherits ImageBaseRotationAnimation
        Public f_imageModifierUtil As ImageModifierUtil
        Public f_androidImageUtil As AndroidImageUtil
        Public f_matrix As Matrix
        Public f_halfWidth As Integer
        Public f_halfHeight As Integer
        Public f_increment As Short
        Public f_originalImage As Image

        Private Sub jfields_AllBinaryFlickerAndroidImageRotationAnimation()
            Me.f_imageModifierUtil = ImageModifierUtil.getInstanceOrCreate()
            Me.f_androidImageUtil = AndroidImageUtil.getInstance()
            Me.f_matrix = New Matrix()
        End Sub
    

        Public Sub New(ByVal originalImage As Image, ByVal image_ As Image, ByVal angleInfo_ As AngleInfo, ByVal totalAngle As Short, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(image_, angleInfo_, totalAngle, animationBehavior_)
            Me.jfields_AllBinaryFlickerAndroidImageRotationAnimation()
        
        Me.f_originalImage = originalImage
        Me.f_halfWidth = (image_.getWidth() >> 1)
        Me.f_halfHeight = (image_.getHeight() >> 1)
        Me.f_increment = (Me.f_angleInfo.getAngleIncrementInfo().getAngleIncrement())
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Dim changed As Boolean = False
        If (Me.getBasicColorP() Is Nothing) OrElse (Me.getBasicColorP().intValue() <> basicColor_.intValue()) Then
            Me.f_imageModifierUtil.setColor(Me.f_originalImage, Me.getImage(), 0, basicColor_)
            changed = True
        End If
        MyBase.setBasicColorP(basicColor_)
        If changed Then
            Me.f_matrix.setRotate(0.0F, CSng(Me.f_halfWidth), CSng(Me.f_halfHeight))
            Me.updateImage()
        End If
        End Sub
    

        Public Overloads Overrides Sub changeBasicColor(ByVal basicColor_ As BasicColor)
        Me.setBasicColorP(basicColor_)
        End Sub
    

        Public Overloads Overrides Sub setAlpha(ByVal alpha As Integer)
        Dim changed As Boolean = False
        If Me.f_alphaP <> alpha Then
            changed = True
        End If
        MyBase.setAlpha(alpha)
        Me.f_imageModifierUtil.setAlpha(Me.f_originalImage, Me.getImage(), 0, Me.f_alphaP)
        If changed Then
            Me.f_matrix.setRotate(0.0F, CSng(Me.f_halfWidth), CSng(Me.f_halfHeight))
            Me.updateImage()
        End If
        End Sub
    

        Public Overloads Overrides Sub nextRotation()
        MyBase.nextRotation()
        Me.f_matrix.setRotate(CSng(Me.f_increment), CSng(Me.f_halfWidth), CSng(Me.f_halfHeight))
        Me.updateImage()
        End Sub
    

        Public Overloads Overrides Sub previousRotation()
        MyBase.previousRotation()
        Me.f_matrix.setRotate(CSng(-CInt(Me.f_increment)), CSng(Me.f_halfWidth), CSng(Me.f_halfHeight))
        Me.updateImage()
        End Sub
    

        Public Overloads Sub updateImage()
        Me.f_androidImageUtil.rotate(Me.getImage(), Me.f_originalImage, Me.f_matrix, Me.f_imageModifierUtil.f_paint)
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        Dim currentFrame As Integer = Me.f_circularIndexUtil.getIndex()
        Me.f_circularIndexUtil.setIndex(index)
        Dim newFrame As Integer = Me.f_circularIndexUtil.getIndex()
        Me.f_angleInfo.adjustAngle(newFrame)
        Me.f_matrix.setRotate((CSng((newFrame - currentFrame))) * CInt(Me.f_increment), CSng(Me.f_halfWidth), CSng(Me.f_halfHeight))
        Me.updateImage()
        End Sub
    End Class

End Namespace

