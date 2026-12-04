' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class ImageAnimationFactory
        Inherits BaseImageAnimationFactory
    

        Public Shared Overloads Function createFactory(ByVal image_ As Image) As ImageAnimationFactory
        Return New ImageAnimationFactory(image_, image_.getWidth(), image_.getHeight(), 0, 0, AnimationBehaviorFactory.getInstance())
        End Function
    

        Public Sub New(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            MyBase.New(image_, PrimitiveIntUtil.getArrayInstance(), width, height, dx, dy, animationBehaviorFactory_)
        
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        Dim scaledImage As Image = Me.f_animationFactoryImageScaleUtil.createImage(Me.getImage(), Me.f_animationFactoryInitializationVisitor.f_width, Me.f_animationFactoryInitializationVisitor.f_height, Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        Dim openGLUtil_ As OpenGLUtil = OpenGLUtil.getInstance()
        scaledImage = openGLUtil_.addImage(scaledImage)
        If (Me.f_animationFactoryInitializationVisitor.f_dx <> 0) OrElse (Me.f_animationFactoryInitializationVisitor.f_dy <> 0) Then
            Me.f_animationFactoryImageScaleUtil.processAdjust(Me)
            Return New AdjustedImageAnimation(scaledImage, Me.f_animationFactoryInitializationVisitor.f_dx, Me.f_animationFactoryInitializationVisitor.f_dy, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Else
            Return New ImageAnimation(scaledImage, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End If
        End Function
    End Class

End Namespace

