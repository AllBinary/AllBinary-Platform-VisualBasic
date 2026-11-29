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
    

        Public Shared Overloads Function createBasicProjectileWeaponPart(ByVal animationInterface As Animation, ByVal weaponLayerCircularStaticPool As WeaponLayerCircularPool) As BasicProjectileWeaponPart
        Return New BasicProjectileWeaponPart(animationInterface, AllBinaryLayer.f_NULL_ALLBINARY_LAYER, weaponLayerCircularStaticPool, WeaponProperties.f_NULL_WEAPON_PROPERTIES, NoScoreable.getInstance(), RelativeRelationship.f_NULL_RELATIVE_RELATIONSHIP)
        End Function
    

        Public Sub New(ByVal animationInterface As Animation, ByVal sourceLayerInterface As AllBinaryLayer, ByVal weaponLayerCircularStaticPool As WeaponLayerCircularPool, ByVal weaponProperties As WeaponProperties, ByVal scoreableInterface As ScoreableInterface, ByVal relativeRelationship As RelativeRelationship)
            MyBase.New(animationInterface, sourceLayerInterface, weaponProperties, scoreableInterface, relativeRelationship)
        
        Me.f_weaponLayerCircularStaticPool = weaponLayerCircularStaticPool
        End Sub
    

        Public Overloads Overrides Sub processScore(ByVal allbinaryLayerManager As AllBinaryLayerManager, ByVal angle As Short, ByVal otherAngle As Short, ByVal weaponProperties As WeaponProperties, ByVal scoreableInterface As ScoreableInterface)
        Dim weaponLayer As WeaponLayer = Me.f_weaponLayerCircularStaticPool.getInstanceWeaponLayer(Me.getOwnerLayerInterface(), Me.f_relativeRelationship.getX(), Me.f_relativeRelationship.getY(), Me.f_relativeRelationship.getZ(), CInt(angle), CInt(otherAngle), weaponProperties, scoreableInterface)
        allbinaryLayerManager.append(weaponLayer)
        End Sub
    End Class

End Namespace

