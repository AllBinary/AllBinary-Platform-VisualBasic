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

    Public Class VectorRotationAnimationInterfaceFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_currentPoints As Integer()()()
        Public f_basicColor As BasicColor
        Public f_animationBehaviorFactory As AnimationBehaviorFactory

        Private Sub jfields_VectorRotationAnimationInterfaceFactory()
            Me.f_currentPoints = NullUtil.getInstance().f_NULL_INT_ARRAY_ARRAY_ARRAY
            Me.f_basicColor = BasicColorFactory.getInstance().f_WHITE
        End Sub
    

        Public Sub New(ByVal currentPoints As Integer()()(), ByVal basicColor_ As BasicColor, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            Me.jfields_VectorRotationAnimationInterfaceFactory()
        Me.f_currentPoints = currentPoints
        Me.setBasicColorP(basicColor_)
        Me.f_animationBehaviorFactory = animationBehaviorFactory_
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Return New VectorRotationAnimation(Me.f_currentPoints, Me.getBasicColorP(), Me.f_animationBehaviorFactory.getOrCreateInstance())
        End Function
    

        Public Overridable Overloads Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        End Sub
    

        Public Overridable Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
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

