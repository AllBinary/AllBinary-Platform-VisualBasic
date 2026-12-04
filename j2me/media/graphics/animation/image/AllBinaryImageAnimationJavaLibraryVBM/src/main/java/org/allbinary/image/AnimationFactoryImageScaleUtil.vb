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

    Public Class AnimationFactoryImageScaleUtil
        Public f_imageScaleUtil As ImageJ2MEScaleUtil
        Public Shared f_instance As AnimationFactoryImageScaleUtil

        Shared Sub New()
            AnimationFactoryImageScaleUtil.f_instance = New AnimationFactoryImageScaleUtil()
        End Sub

        Public Sub New()
            Me.jfields_AnimationFactoryImageScaleUtil()
        End Sub

        Private Sub jfields_AnimationFactoryImageScaleUtil()
            Me.f_imageScaleUtil = ImageJ2MEScaleUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AnimationFactoryImageScaleUtil
        Return AnimationFactoryImageScaleUtil.f_instance
        End Function
    

        Public Overridable Overloads Function createImage(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal scaleWidth As Integer, ByVal scaleHeight As Integer) As Image
        Dim scaledImage As Image = Nothing
        If (scaleWidth <> 0) AndAlso (scaleHeight <> 0) Then
            Dim scaleX As Single = (CSng(scaleWidth)) / (CSng(width))
            Dim scaleY As Single = (CSng(scaleHeight)) / (CSng(height))
            If ((scaleX = 1.0F) AndAlso (scaleY = 1.0F)) OrElse ((scaleX = 0.0F) OrElse (scaleY = 0.0F)) Then
                scaledImage = image_
            Else
                Dim scaledWidth As Integer = JR.d2i((scaleX * width))
                Dim scaledHeight As Integer = JR.d2i((scaleY * height))
                scaledImage = Me.f_imageScaleUtil.scale(image_, scaledWidth, scaledHeight)
            End If
        Else
            scaledImage = image_
        End If
        Return scaledImage
        End Function
    

        Public Overridable Overloads Sub processAdjust(ByVal baseImageAnimationFactory_ As BaseImageAnimationFactory)
        Dim scaleProperties_ As ScaleProperties = baseImageAnimationFactory_.getScalePropertiesP()
        If (scaleProperties_.f_scaleWidth <> 0) AndAlso (scaleProperties_.f_scaleHeight <> 0) Then
            Dim animationFactoryInitializationVisitor_ As AnimationFactoryInitializationVisitor = baseImageAnimationFactory_.getAnimationFactoryInitializationVisitorP()
            Dim scaleX As Single = (CSng(scaleProperties_.f_scaleWidth)) / (CSng(animationFactoryInitializationVisitor_.f_width))
            Dim scaleY As Single = (CSng(scaleProperties_.f_scaleHeight)) / (CSng(animationFactoryInitializationVisitor_.f_height))
            If ((scaleX = 1.0F) AndAlso (scaleY = 1.0F)) OrElse ((scaleX = 0.0F) OrElse (scaleY = 0.0F)) Then
            Else
                animationFactoryInitializationVisitor_.f_dx = JR.d2i((animationFactoryInitializationVisitor_.f_originalDx * scaleX))
                animationFactoryInitializationVisitor_.f_dy = JR.d2i((animationFactoryInitializationVisitor_.f_originalDy * scaleY))
            End If
        Else
        End If
        End Sub
    End Class

End Namespace

