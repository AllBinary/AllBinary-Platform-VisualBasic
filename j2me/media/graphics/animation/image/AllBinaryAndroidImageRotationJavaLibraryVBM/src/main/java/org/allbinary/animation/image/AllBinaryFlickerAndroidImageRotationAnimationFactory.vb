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

    Public Class AllBinaryFlickerAndroidImageRotationAnimationFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_image As Image
        Public f_angleIncrement As Short
        Public f_animationBehaviorFactory As AnimationBehaviorFactory

        Private Sub jfields_AllBinaryFlickerAndroidImageRotationAnimationFactory()
            Me.f_image = NullImage.f_NULL_IMAGE
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal angleIncrement As Short, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            Me.jfields_AllBinaryFlickerAndroidImageRotationAnimationFactory()
        Me.setImage(image_)
        Me.f_angleIncrement = angleIncrement
        Me.f_animationBehaviorFactory = animationBehaviorFactory_
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Dim image_ As Image = ImageCopyUtil.getInstance().createImage(Me.getImage())
        Return New AllBinaryFlickerAndroidImageRotationAnimation(Me.getImage(), image_, AngleInfo.getInstance(Me.f_angleIncrement), AngleFactory.getInstance().f_TOTAL_ANGLE, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End Function
    

        Public Overridable Overloads Function getAngleIncrement() As Short
        Return Me.f_angleIncrement
        End Function
    

        Public Overridable Overloads Sub setImage(ByVal image_ As Image)
        Me.f_image = image_
        End Sub
    

        Public Overridable Overloads Function getImage() As Image
        Return Me.f_image
        End Function
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        End Sub

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub
    End Class

End Namespace

