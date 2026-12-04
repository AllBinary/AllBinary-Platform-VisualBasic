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

    Public Class VectorExplosionAnimationFactory
        Implements ProceduralAnimationInterfaceFactoryInterface
        Public f_vectorExplosionGenerator As VectorExplosionGenerator
        Public f_basicColor As BasicColor
        Public f_animationBehaviorFactory As AnimationBehaviorFactory

        Private Sub jfields_VectorExplosionAnimationFactory()
            Me.f_vectorExplosionGenerator = VectorExplosionGenerator.getInstance()
            Me.f_basicColor = BasicColorFactory.getInstance().f_WHITE
        End Sub
    

        Public Sub New(ByVal basicColor_ As BasicColor, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            Me.jfields_VectorExplosionAnimationFactory()
        Me.f_animationBehaviorFactory = animationBehaviorFactory_
        Me.setBasicColorP(basicColor_)
        End Sub
    

        Public Overridable Overloads Function getInstanceAnimation(ByVal animationInterface_ As Animation) As Animation
        Dim vectorRotationAnimationInterface As VectorAnimationInterface = CType(animationInterface_, VectorAnimationInterface)
        Dim frame As Integer = vectorRotationAnimationInterface.getFrame()
        Dim framePoints As Integer()() = vectorRotationAnimationInterface.getPoints(frame)
        Dim points As Integer()()() = Me.f_vectorExplosionGenerator.getInstance(framePoints, 6, Me.f_vectorExplosionGenerator.f_ROTATION)
        Return New VectorRotationAnimation(points, Me.getBasicColorP(), Me.f_animationBehaviorFactory.getOrCreateInstance())
        End Function
    

        Public Overloads Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        Me.f_basicColor = basicColor_
        End Sub
    

        Public Overloads Function getBasicColorP() As BasicColor
        Return Me.f_basicColor
        End Function

        Private Function jimpl_ProceduralAnimationInterfaceFactoryInterface_getInstanceAnimation_1(ByVal jp0 As Animation) As Animation Implements ProceduralAnimationInterfaceFactoryInterface.getInstanceAnimation
            Return Me.getInstanceAnimation(jp0)
        End Function
    End Class

End Namespace

