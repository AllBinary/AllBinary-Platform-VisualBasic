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

    Public Class AnimationFactorySpriteScaleUtil
        Public f_imageCache As ImageCache
        Public f_imageScaleUtil As ImageScaleUtil
        Public f_openGLUtil As OpenGLUtil
        Public f_j2seMath As J2SEMath
        Public f_openGLESImageExclusionUtil As OpenGLESImageExclusionUtil
        Public Shared f_instance As AnimationFactorySpriteScaleUtil

        Shared Sub New()
            AnimationFactorySpriteScaleUtil.f_instance = New AnimationFactorySpriteScaleUtil()
        End Sub

        Public Sub New()
            Me.jfields_AnimationFactorySpriteScaleUtil()
        End Sub

        Private Sub jfields_AnimationFactorySpriteScaleUtil()
            Me.f_imageCache = ImageCacheFactory.getInstance()
            Me.f_imageScaleUtil = ImageScaleUtil.getInstance()
            Me.f_openGLUtil = OpenGLUtil.getInstance()
            Me.f_j2seMath = J2SEMath.getInstance()
            Me.f_openGLESImageExclusionUtil = OpenGLESImageExclusionUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AnimationFactorySpriteScaleUtil
        Return AnimationFactorySpriteScaleUtil.f_instance
        End Function
    

        Public Overridable Overloads Function createImage(ByVal image_ As Image, ByVal width As Integer, ByVal height As Integer, ByVal scaleWidth As Integer, ByVal scaleHeight As Integer) As Sprite
        Dim spriteFactory_ As SpriteFactory = SpriteFactory.getInstance()
        Dim sprite_ As Sprite = Nothing
        Dim scaledImage As Image = Nothing
        If (scaleWidth <> 0) AndAlso (scaleHeight <> 0) Then
            Dim scaleX As Single = (CSng(scaleWidth)) / (CSng(width))
            Dim scaleY As Single = (CSng(scaleHeight)) / (CSng(height))
            If ((scaleX = 1.0F) AndAlso (scaleY = 1.0F)) OrElse ((scaleX = 0.0F) OrElse (scaleY = 0.0F)) Then
                scaledImage = Me.f_openGLUtil.addImage(image_)
                sprite_ = spriteFactory_.createSprite(scaledImage, width, height)
            Else
                If Me.f_openGLESImageExclusionUtil.isCustomScaling(image_) Then
                    Dim width2 As Integer = Me.f_j2seMath.round((scaleWidth) - 0.5F)
                    Dim height2 As Integer = Me.f_j2seMath.round((scaleHeight) - 0.5F)
                    Dim multiplesOf16Width As Integer = width2 \ 16
                    Dim by16Width As Integer = multiplesOf16Width * 16
                    scaleX = (CSng(by16Width)) / width
                    Dim multiplesOf16Height As Integer = height2 \ 16
                    Dim by16Height As Integer = multiplesOf16Height * 16
                    scaleY = (CSng(by16Height)) / height
                    If scaleWidth < width Then
                        scaleX = scaleX * 2.35F
                    End If
                    If scaleHeight < height Then
                        scaleY = scaleY * 2.35F
                    End If
                End If
                scaledImage = Me.f_imageScaleUtil.createImage2(Me.f_imageCache, image_, scaleX, 1.0F, scaleY, 1.0F, True)
                sprite_ = spriteFactory_.createSprite(scaledImage, JR.d2i((width * scaleX)), JR.d2i((height * scaleY)))
            End If
        Else
            scaledImage = Me.f_openGLUtil.addImage(image_)
            sprite_ = spriteFactory_.createSprite(scaledImage, width, height)
        End If
        Return sprite_
        End Function
    End Class

End Namespace

