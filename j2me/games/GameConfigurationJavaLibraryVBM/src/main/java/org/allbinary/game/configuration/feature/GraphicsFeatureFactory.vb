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

    Public Class GraphicsFeatureFactory
        Public f_NONE As GraphicsFeature
        Public f_TRANSPARENT_IMAGE_CREATION As GraphicsFeature
        Public f_IMAGE_GRAPHICS As GraphicsFeature
        Public f_IMAGE_ROTATION_ON_THE_FLY As GraphicsFeature
        Public f_IMAGE_TO_ARRAY_GRAPHICS As GraphicsFeature
        Public f_SPRITE_QUARTER_ROTATION_GRAPHICS As GraphicsFeature
        Public f_SPRITE_FULL_GRAPHICS As GraphicsFeature
        Public f_VECTOR_GRAPHICS As GraphicsFeature
        Public f_VECTOR_TO_IMAGE_GRAPHICS As GraphicsFeature
        Public Shared f_instance As GraphicsFeatureFactory

        Shared Sub New()
            GraphicsFeatureFactory.f_instance = New GraphicsFeatureFactory()
        End Sub

        Private Sub jfields_GraphicsFeatureFactory()
            Me.f_NONE = New GraphicsFeature(StringUtil.getInstance().f_NULL_STRING)
            Me.f_TRANSPARENT_IMAGE_CREATION = New GraphicsFeature("Transparent Image Creation")
            Me.f_IMAGE_GRAPHICS = New GraphicsFeature("Image Graphics")
            Me.f_IMAGE_ROTATION_ON_THE_FLY = New GraphicsFeature("Image Rotated On The Fly")
            Me.f_IMAGE_TO_ARRAY_GRAPHICS = New GraphicsFeature("Image To Array Graphics")
            Me.f_SPRITE_QUARTER_ROTATION_GRAPHICS = New GraphicsFeature("Sprite Quarter Rotation Graphics")
            Me.f_SPRITE_FULL_GRAPHICS = New GraphicsFeature("Sprite Full Rotation Graphics")
            Me.f_VECTOR_GRAPHICS = New GraphicsFeature("BasicArrayList Graphics")
            Me.f_VECTOR_TO_IMAGE_GRAPHICS = New GraphicsFeature("BasicArrayList To Image Graphics")
        End Sub
    

        Public Shared Overloads Function getInstance() As GraphicsFeatureFactory
        Return GraphicsFeatureFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_GraphicsFeatureFactory()
        End Sub
    End Class

End Namespace

