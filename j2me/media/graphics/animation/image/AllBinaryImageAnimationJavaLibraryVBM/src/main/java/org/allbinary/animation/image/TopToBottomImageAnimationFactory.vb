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

    Public Class TopToBottomImageAnimationFactory
        Inherits BaseImageAnimationFactory
    

        Public Sub New(ByVal image_ As Image, ByVal sequenceArray As Integer(), ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            MyBase.New(image_, sequenceArray, image_.getWidth(), image_.getHeight(), 0, 0, animationBehaviorFactory_)
        
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        Dim scaledImage As Image = Me.f_animationFactoryImageScaleUtil.createImage(Me.getImage(), Me.f_animationFactoryInitializationVisitor.f_width, Me.f_animationFactoryInitializationVisitor.f_height, Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        Return New TopToBottomImageAnimation(scaledImage, Me.getSequenceArray(), Me.f_animationBehaviorFactory.getOrCreateInstance())
        End Function
    End Class

End Namespace

