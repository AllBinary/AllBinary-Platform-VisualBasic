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

    Public Class AllBinaryArrayImageRotationAnimationFactory
        Inherits BaseImageAnimationFactory
        Public f_imageArray As Image()
        Public f_angleIncrement As Integer

        Private Sub jfields_AllBinaryArrayImageRotationAnimationFactory()
            Me.f_imageArray = NullImage.f_NULL_IMAGE_ARRAY
        End Sub
    

        Public Shared Overloads Function createFactory(ByVal image_ As Image, ByVal dx As Integer, ByVal dy As Integer) As AllBinaryArrayImageRotationAnimationFactory
        Dim arrayImageRotationAnimationFactory As AllBinaryArrayImageRotationAnimationFactory = New AllBinaryArrayImageRotationAnimationFactory(image_, image_.getWidth(), image_.getHeight(), CInt(AngleFactory.getInstance().f_TOTAL_ANGLE) \ GameConfigurationCentral.getInstance().getGameControlFidelity(), AnimationBehaviorFactory.getInstance())
        arrayImageRotationAnimationFactory.initDXY(dx, dy)
        Return arrayImageRotationAnimationFactory
        End Function
    

        Public Shared Overloads Function createFactoryA(ByVal image_ As Image, ByVal dx As Integer, ByVal dy As Integer, ByVal angleIncrement As Integer) As AllBinaryArrayImageRotationAnimationFactory
        Dim arrayImageRotationAnimationFactory As AllBinaryArrayImageRotationAnimationFactory = New AllBinaryArrayImageRotationAnimationFactory(image_, image_.getWidth(), image_.getHeight(), angleIncrement, AnimationBehaviorFactory.getInstance())
        arrayImageRotationAnimationFactory.initDXY(dx, dy)
        Return arrayImageRotationAnimationFactory
        End Function
    

        Public Sub New(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal angleIncrement As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            MyBase.New(image_, PrimitiveIntUtil.getArrayInstance(), width, height, 0, 0, animationBehaviorFactory_)
            Me.jfields_AllBinaryArrayImageRotationAnimationFactory()
        
        Me.f_angleIncrement = angleIncrement
        Me.init()
        End Sub
    

        Public Overloads Sub init()
        Me.setImageArray(ImageToRotationImageArrayUtil.getInstance().generate(Me.getImage(), Me.getAngleIncrement(), CInt(AngleFactory.getInstance().f_TOTAL_ANGLE)))
        End Sub
    

        Public Overloads Sub initDXY(ByVal dx As Integer, ByVal dy As Integer)
        Me.f_animationFactoryInitializationVisitor.f_dx = dx
        Me.f_animationFactoryInitializationVisitor.f_dy = dy
        Me.f_animationFactoryInitializationVisitor.f_originalDx = dx
        Me.f_animationFactoryInitializationVisitor.f_originalDy = dy
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        Dim scaledImageArray As Image() = New Image((Me.f_imageArray.Length) - 1) {}
        Dim size As Integer = scaledImageArray.Length
        Dim image_ As Image = Me.getImage()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            scaledImageArray(index) = Me.f_animationFactoryImageScaleUtil.createImage(image_, image_.getWidth(), image_.getHeight(), Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Me.f_animationFactoryImageScaleUtil.processAdjust(Me)
            Return New AdjustedImageArrayRotationAnimation(scaledImageArray, AngleInfo.getInstance(CShort(Me.getAngleIncrement())), CInt(AngleFactory.getInstance().f_TOTAL_ANGLE), Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New ImageArrayRotationAnimation(scaledImageArray, AngleInfo.getInstance(CShort(Me.getAngleIncrement())), CInt(AngleFactory.getInstance().f_TOTAL_ANGLE), Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    

        Public Overridable Overloads Sub setImageArray(ByVal imageArray As Image())
        Me.f_imageArray = imageArray
        End Sub
    

        Public Overridable Overloads Function getAngleIncrement() As Integer
        Return Me.f_angleIncrement
        End Function
    End Class

End Namespace

