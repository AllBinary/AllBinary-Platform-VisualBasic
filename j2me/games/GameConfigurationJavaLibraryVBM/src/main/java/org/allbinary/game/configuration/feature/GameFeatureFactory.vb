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

    Public Class GameFeatureFactory
        Public f_SOUND As GameFeature
        Public f_MUSIC As GameFeature
        Public f_SCREEN_SHAKE As Feature
        Public f_POST_IMAGE_LOADING_MODIFICATION As Feature
        Public f_HEALTH_BARS As GameFeature
        Public f_DAMAGE_FLOATERS As GameFeature
        Public f_GAME_INPUT_LAYER_PROCESSOR As GameFeature
        Public f_ARTIFICIAL_INTELLEGENCE_PROCESSOR As GameFeature
        Public f_COLLIDABLE_INTERFACE_LAYER_PROCESSOR As GameFeature
        Public f_TICKABLE_LAYER_PROCESSOR As GameFeature
        Public f_CHEATING As GameFeature
        Public f_DROPPED_ITEMS As GameFeature
        Public f_DROPPED_ITEMS_FROM_DEATH As GameFeature
        Public f_TEST_DESTROYED_LAYER_PROCESSOR As GameFeature
        Public f_COLLISIONS_WITH_SOURCE As GameFeature
        Public f_COLLISIONS_FORCED_TWO_DIMENSIONAL As GameFeature
        Public Shared f_instance As GameFeatureFactory

        Shared Sub New()
            GameFeatureFactory.f_instance = New GameFeatureFactory()
        End Sub

        Private Sub jfields_GameFeatureFactory()
            Me.f_SOUND = New GameFeature("Sound")
            Me.f_MUSIC = New GameFeature("Music")
            Me.f_SCREEN_SHAKE = New Feature("Screen Shake")
            Me.f_POST_IMAGE_LOADING_MODIFICATION = New Feature("Post Image Loading Modification (Scaling, Rotation, or Other)")
            Me.f_HEALTH_BARS = New GameFeature("Health Bars")
            Me.f_DAMAGE_FLOATERS = New GameFeature("Damage Floaters")
            Me.f_GAME_INPUT_LAYER_PROCESSOR = New GameFeature("Game Input Layer Processor")
            Me.f_ARTIFICIAL_INTELLEGENCE_PROCESSOR = New GameFeature("Artificial Intelligence Layer Processor")
            Me.f_COLLIDABLE_INTERFACE_LAYER_PROCESSOR = New GameFeature("Collidable Interface Layer Processor")
            Me.f_TICKABLE_LAYER_PROCESSOR = New GameFeature("Tickable Layer Processor")
            Me.f_CHEATING = New GameFeature("Cheating")
            Me.f_DROPPED_ITEMS = New GameFeature("Drops")
            Me.f_DROPPED_ITEMS_FROM_DEATH = New GameFeature("Drops from Dead")
            Me.f_TEST_DESTROYED_LAYER_PROCESSOR = New GameFeature("Destroyed Layer Processor")
            Me.f_COLLISIONS_WITH_SOURCE = New GameFeature("Allow Collisions With Source")
            Me.f_COLLISIONS_FORCED_TWO_DIMENSIONAL = New GameFeature("Collisions Forced Two Dimensional")
        End Sub
    

        Public Shared Overloads Function getInstance() As GameFeatureFactory
        Return GameFeatureFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_GameFeatureFactory()
        End Sub
    End Class

End Namespace

