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

    Public Class VectorToImageArrayRotationAnimationFactory
        Inherits BaseImageAnimationFactory
        Public f_imageArray As Image()
        Public f_angleIncrement As Integer

        Private Sub jfields_VectorToImageArrayRotationAnimationFactory()
            Me.f_imageArray = NullImage.f_NULL_IMAGE_ARRAY
        End Sub
    

        Public Sub New(ByVal vectorInfo_ As VectorInfo, ByVal basicColor_ As BasicColor, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            MyBase.New(AnimationFrameToImageUtil.getInstance().getInstanceTranslate(vectorInfo_.getWidth(), vectorInfo_.getHeight(), VectorAnimation.createVectorAnimation(vectorInfo_.getPoints(), basicColor_, animationBehaviorFactory_.getOrCreateInstance())), PrimitiveIntUtil.getArrayInstance(), 0, 0, 0, 0, animationBehaviorFactory_)
            Me.jfields_VectorToImageArrayRotationAnimationFactory()
        
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub init()
        Dim angleFactory_ As AngleFactory = AngleFactory.getInstance()
        Me.f_angleIncrement = CInt(angleFactory_.f_TOTAL_ANGLE) \ GameConfigurationCentral.getInstance().getGameControlFidelity()
        Me.f_imageArray = ImageToRotationImageArrayUtil.getInstance().generate(Me.getImage(), Me.getAngleIncrement(), CInt(angleFactory_.f_TOTAL_ANGLE))
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Return New AdjustedImageArrayRotationAnimation(Me.f_imageArray, AngleInfo.getInstance(CShort(Me.getAngleIncrement())), CInt(AngleFactory.getInstance().f_TOTAL_ANGLE), Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return AdjustedImageArrayRotationAnimation.createAnimation(Me.f_imageArray, AngleInfo.getInstance(CShort(Me.f_angleIncrement)), CInt(AngleFactory.getInstance().f_TOTAL_ANGLE), Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    

        Public Overridable Overloads Function getAngleIncrement() As Integer
        Return Me.f_angleIncrement
        End Function
    

        Public Overloads Overrides Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        End Sub
    End Class

End Namespace

