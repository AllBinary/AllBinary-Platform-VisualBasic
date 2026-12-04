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

    Public Class AllBinaryScreenRelationalImageAnimationInterfaceFactory
        Inherits BaseImageAnimationFactory
        Public f_lastImage As Image

        Private Sub jfields_AllBinaryScreenRelationalImageAnimationInterfaceFactory()
            Me.f_lastImage = NullImage.f_NULL_IMAGE
        End Sub
    

        Public Sub New(ByVal image_ As Image, ByVal animationBehaviorFactory_ As AnimationBehaviorFactory)
            MyBase.New(image_, PrimitiveIntUtil.getArrayInstance(), 0, 0, 0, 0, animationBehaviorFactory_)
            Me.jfields_AllBinaryScreenRelationalImageAnimationInterfaceFactory()
        
        If Not JR.same(Me.f_lastImage, NullImage.f_NULL_IMAGE) Then
            Dim androidImageInterface_ As AndroidImageInterface = CType(Me.f_lastImage, AndroidImageInterface)
            androidImageInterface_.getBitmap().recycle()
        End If
        Dim scale As Single = ScreenRelationalUtil.getInstance().getScaleImage(image_)
        Me.f_lastImage = ImageScaleUtil.getInstance().createImage(GameFeatureImageCacheFactory.getInstance(), Me.getImage(), scale, scale, False)
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal instanceId As Integer) As Animation
        Return New ImageAnimation(Me.f_lastImage, Me.f_animationBehaviorFactory.getOrCreateInstance())
        End Function
    End Class

End Namespace

