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

    Public Class BasicProjectileWeaponPart
        Inherits BasicWeaponPart
        Public f_weaponLayerCircularStaticPool As WeaponLayerCircularPool
    

        Public Shared Overloads Function createBasicProjectileWeaponPart(ByVal animationInterface_ As Animation, ByVal weaponLayerCircularStaticPool As WeaponLayerCircularPool) As BasicProjectileWeaponPart
        Return New BasicProjectileWeaponPart(animationInterface_, AllBinaryLayer.f_NULL_ALLBINARY_LAYER, weaponLayerCircularStaticPool, WeaponProperties.f_NULL_WEAPON_PROPERTIES, NoScoreable.getInstance(), RelativeRelationship.f_NULL_RELATIVE_RELATIONSHIP)
        End Function
    

        Public Sub New(ByVal animationInterface_ As Animation, ByVal sourceLayerInterface As AllBinaryLayer, ByVal weaponLayerCircularStaticPool As WeaponLayerCircularPool, ByVal weaponProperties_ As WeaponProperties, ByVal scoreableInterface_ As ScoreableInterface, ByVal relativeRelationship_ As RelativeRelationship)
            MyBase.New(animationInterface_, sourceLayerInterface, weaponProperties_, scoreableInterface_, relativeRelationship_)
        
        Me.f_weaponLayerCircularStaticPool = weaponLayerCircularStaticPool
        End Sub
    

        Public Overloads Overrides Sub processScore(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal angle As Short, ByVal otherAngle As Short, ByVal weaponProperties_ As WeaponProperties, ByVal scoreableInterface_ As ScoreableInterface)
        Dim weaponLayer_ As WeaponLayer = Me.f_weaponLayerCircularStaticPool.getInstanceWeaponLayer(Me.getOwnerLayerInterface(), Me.f_relativeRelationship.getX(), Me.f_relativeRelationship.getY(), Me.f_relativeRelationship.getZ(), CInt(angle), CInt(otherAngle), weaponProperties_, scoreableInterface_)
        allbinaryLayerManager_.append(weaponLayer_)
        End Sub
    End Class

End Namespace

