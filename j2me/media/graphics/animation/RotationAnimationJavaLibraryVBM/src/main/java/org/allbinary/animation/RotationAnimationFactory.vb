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

    Public Class RotationAnimationFactory
        Implements AnimationInterfaceFactoryInterface, ProceduralAnimationInterfaceFactoryInterface
        Public f_totalAngle As Short
        Public f_angleIncrement As Short
    

        Public Shared Overloads Function createFactory() As RotationAnimationFactory
        Dim totalAngle As Short = AngleFactory.getInstance().f_TOTAL_ANGLE
        Return New RotationAnimationFactory(totalAngle, CShort((CInt(totalAngle) \ GameConfigurationCentral.getInstance().getGameControlFidelity())))
        End Function
    

        Public Sub New(ByVal totalAngle As Short, ByVal angleIncrement As Short)
        Me.f_totalAngle = totalAngle
        Me.f_angleIncrement = angleIncrement
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Return NullRotationAnimation.createTotalAngle(AngleInfo.getInstance(Me.f_angleIncrement), Me.f_totalAngle, AnimationBehavior.getInstance())
        End Function
    

        Public Overridable Overloads Function getInstanceAnimation(ByVal animationInterface_ As Animation) As Animation
        Return NullRotationAnimation.createTotalAngle(AngleInfo.getInstance(Me.f_angleIncrement), Me.f_totalAngle, AnimationBehavior.getInstance())
        End Function
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        End Sub

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub

        Private Function jimpl_ProceduralAnimationInterfaceFactoryInterface_getInstanceAnimation_1(ByVal jp0 As Animation) As Animation Implements ProceduralAnimationInterfaceFactoryInterface.getInstanceAnimation
            Return Me.getInstanceAnimation(jp0)
        End Function
    End Class

End Namespace

