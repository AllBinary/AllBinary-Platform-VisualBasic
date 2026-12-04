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

    Public Class IndependentVectorExplosionRotationAnimationFactory
        Implements ProceduralAnimationInterfaceFactoryInterface
        Public f_framePoints As Integer()()()
        Public f_vectorInfo As VectorInfo
        Public f_basicColor As BasicColor
        Public f_vectorAnimationFactoryInterface As VectorAnimationFactoryInterface
        Public f_vectorExplosionGenerator As VectorExplosionGenerator

        Private Sub jfields_IndependentVectorExplosionRotationAnimationFactory()
            Me.f_framePoints = NullUtil.getInstance().f_NULL_INT_ARRAY_ARRAY_ARRAY
            Me.f_vectorExplosionGenerator = VectorExplosionGenerator.getInstance()
        End Sub
    

        Public Sub New(ByVal vectorInfo_ As VectorInfo, ByVal basicColor_ As BasicColor, ByVal vectorAnimationFactoryInterface_ As VectorAnimationFactoryInterface)
            Me.jfields_IndependentVectorExplosionRotationAnimationFactory()
        Me.f_vectorInfo = vectorInfo_
        Me.f_basicColor = basicColor_
        Me.f_vectorAnimationFactoryInterface = vectorAnimationFactoryInterface_
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.f_framePoints = VectorRotationGenerator.getInstance().getInstance(Me.f_vectorInfo)
        End Sub
    

        Public Overridable Overloads Function getInstanceAnimation(ByVal animationInterface_ As Animation) As Animation
        Dim frame As Integer = 0
        If animationInterface_ IsNot Nothing Then
            Dim rotationAnimationInterface As IndexedAnimation = CType(animationInterface_, IndexedAnimation)
            frame = rotationAnimationInterface.getFrame()
        End If
        Dim points As Integer()()() = Me.f_vectorExplosionGenerator.getInstance(Me.f_framePoints(frame), 6, Me.f_vectorExplosionGenerator.f_ROTATION)
        Return Me.f_vectorAnimationFactoryInterface.getInstance(points, Me.f_basicColor)
        End Function

        Private Function jimpl_ProceduralAnimationInterfaceFactoryInterface_getInstanceAnimation_1(ByVal jp0 As Animation) As Animation Implements ProceduralAnimationInterfaceFactoryInterface.getInstanceAnimation
            Return Me.getInstanceAnimation(jp0)
        End Function
    End Class

End Namespace

