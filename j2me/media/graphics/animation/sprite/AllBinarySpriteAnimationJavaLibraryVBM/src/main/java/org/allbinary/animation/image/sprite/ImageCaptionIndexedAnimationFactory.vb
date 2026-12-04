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

    Public Class ImageCaptionIndexedAnimationFactory
        Implements AnimationInterfaceFactoryInterface
        Public f_animationFactoryImageScaleUtil As AnimationFactoryImageScaleUtil
        Public f_animationFactorySpriteScaleUtil As AnimationFactorySpriteScaleUtil
        Public f_captionImage As Image
        Public f_spriteMovieImage As Image
        Public f_frameWidth As Integer
        Public f_frameHeight As Integer
        Public f_captionDx As Integer
        Public f_captionDy As Integer
        Public f_dx As Integer
        Public f_dy As Integer
        Public f_time As Integer
        Public f_soundInterface As Sound
        Public f_scaleProperties As ScaleProperties
        Public f_animationBehaviorFactory As AnimationBehaviorFactory

        Private Sub jfields_ImageCaptionIndexedAnimationFactory()
            Me.f_animationFactoryImageScaleUtil = AnimationFactoryImageScaleUtil.getInstance()
            Me.f_animationFactorySpriteScaleUtil = AnimationFactorySpriteScaleUtil.getInstance()
            Me.f_scaleProperties = ScaleProperties.f_instance
        End Sub
    

        Public Sub New(ByVal captionImage As Image, ByVal spriteMovieImage As Image, ByVal soundInterface_ As Sound, ByVal frameWidth As Integer, ByVal frameHeight As Integer, ByVal captionDx As Integer, ByVal captionDy As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal time As Integer, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            Me.jfields_ImageCaptionIndexedAnimationFactory()
        If JR.same(animationBehaviorFactory_, AnimationBehaviorFactory.getInstance()) Then
            ForcedLogUtil.log("Using default AnimationBehaviorFactory with IndexedAnimationFactory", Me)
        End If
        Me.f_captionImage = captionImage
        Me.f_spriteMovieImage = spriteMovieImage
        Me.f_frameWidth = frameWidth
        Me.f_frameHeight = frameHeight
        Me.f_captionDx = captionDx
        Me.f_captionDy = captionDy
        Me.f_dx = dx
        Me.f_dy = dy
        Me.f_time = time
        Me.f_soundInterface = soundInterface_
        Me.f_animationBehaviorFactory = animationBehaviorFactory_
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal instanceId As Integer) As Animation
        Dim scaledImage As Image = Me.f_animationFactoryImageScaleUtil.createImage(Me.f_captionImage, Me.f_captionImage.getWidth(), Me.f_captionImage.getHeight(), Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        Dim animationInterface_ As Animation = New ImageAnimation(scaledImage, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Dim sprite_ As Sprite = Me.f_animationFactorySpriteScaleUtil.createImage(Me.f_spriteMovieImage, Me.f_frameWidth, Me.f_frameHeight, Me.f_scaleProperties.f_scaleWidth, Me.f_scaleProperties.f_scaleHeight)
        Dim movieIndexedAnimationInterface As IndexedAnimation = New SpriteIndexedAnimation(sprite_, Me.f_spriteMovieImage, BasicColorUtil.getInstance().f_ZERO_ARRAY, Me.f_animationBehaviorFactory.getOrCreateInstance())
        Dim player_ As Player = Me.f_soundInterface.getPlayerP()
        If player_ Is Nothing Then
            Throw JR.toThrow(New JException("Sound Was not Initialized"))
        End If
        Return New CaptionIndexedAnimation(animationInterface_, movieIndexedAnimationInterface, player_, Me.f_captionDx, Me.f_captionDy, Me.f_dx, Me.f_dy, Me.f_time, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End Function
    

        Public Overridable Overloads Sub setInitialScale(ByVal scaleProperties_ As ScaleProperties)
        Me.f_scaleProperties = scaleProperties_
        End Sub

        Private Function jimpl_AnimationInterfaceFactoryInterface_getInstance_1(ByVal jp0 As Integer) As Animation Implements AnimationInterfaceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function

        Private Sub jimpl_AnimationInterfaceFactoryInterface_setInitialScale_2(ByVal jp0 As ScaleProperties) Implements AnimationInterfaceFactoryInterface.setInitialScale
            Me.setInitialScale(jp0)
        End Sub
    End Class

End Namespace

