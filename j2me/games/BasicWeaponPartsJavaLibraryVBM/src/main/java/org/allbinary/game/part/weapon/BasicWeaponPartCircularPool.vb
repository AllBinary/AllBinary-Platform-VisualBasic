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

    Public Class BasicWeaponPartCircularPool
        Public f_basicWeaponPart As BasicWeaponPart
        Public Shared f_NULL_BASIC_WEAPON_PART_CIRCULAR_POOL As BasicWeaponPartCircularPool

        Shared Sub New()
            BasicWeaponPartCircularPool.f_NULL_BASIC_WEAPON_PART_CIRCULAR_POOL = New BasicWeaponPartCircularPool()
        End Sub

        Public Sub New()
            Me.jfields_BasicWeaponPartCircularPool()
        End Sub

        Private Sub jfields_BasicWeaponPartCircularPool()
            Me.f_basicWeaponPart = BasicWeaponPart.f_NULL_BASIC_WEAPON_PART
        End Sub
    

        Public Overridable Overloads Sub init(ByVal basicWeaponPartFactoryInterface_ As BasicWeaponPartFactoryInterface)
        Me.f_basicWeaponPart = basicWeaponPartFactoryInterface_.getInstance()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal sourceLayerInterface As AllBinaryLayer, ByVal weaponProperties_ As WeaponProperties, ByVal scoreableInterface_ As ScoreableInterface, ByVal relativeRelationship_ As RelativeRelationship) As BasicWeaponPart
        Me.f_basicWeaponPart.init(sourceLayerInterface, weaponProperties_, scoreableInterface_, relativeRelationship_)
        Return Me.f_basicWeaponPart
        End Function
    End Class

End Namespace

