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

    Public Class ImageArrayAnimationFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_dx As Integer
        Public f_dy As Integer
        Public f_imageArray As Image()
        Public f_animationBehaviorFactory As AnimationBehaviorFactory

        Private Sub jfields_ImageArrayAnimationFactory()
            Me.f_dx = 0
            Me.f_dy = 0
        End Sub
    

        Public Sub New(ByVal imageArray As Image(), ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            Me.jfields_ImageArrayAnimationFactory()
        Me.f_imageArray = imageArray
        Me.f_animationBehaviorFactory = animationBehaviorFactory_
        Me.f_dx = dx
        Me.f_dy = dy
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        If (Me.f_dx <> 0) OrElse (Me.f_dy <> 0) Then
            Return New AdjustedImageArrayAnimation(Me.f_imageArray, Me.f_dx, Me.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New ImageArrayAnimation(Me.f_imageArray, AnimationBehavior.getInstance())
        End If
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

