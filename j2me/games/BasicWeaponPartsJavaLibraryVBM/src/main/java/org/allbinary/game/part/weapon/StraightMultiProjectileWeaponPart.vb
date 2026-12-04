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

    Public Class StraightMultiProjectileWeaponPart
        Inherits BasicWeaponPart
        Public f_weaponLayerCircularStaticPool As WeaponLayerCircularPool
        Public f_total As Integer
        Public f_noDecimalTrigTable As NoDecimalTrigTable

        Private Sub jfields_StraightMultiProjectileWeaponPart()
            Me.f_noDecimalTrigTable = NoDecimalTrigTable.getInstance()
        End Sub
    

        Public Shared Overloads Function createStraightMultiProjectileWeaponPart(ByVal animationInterface_ As Animation, ByVal weaponLayerCircularStaticPool As WeaponLayerCircularPool) As StraightMultiProjectileWeaponPart
        Return New StraightMultiProjectileWeaponPart(animationInterface_, AllBinaryLayer.f_NULL_ALLBINARY_LAYER, weaponLayerCircularStaticPool, 2, WeaponProperties.f_NULL_WEAPON_PROPERTIES, NoScoreable.getInstance(), RelativeRelationship.f_NULL_RELATIVE_RELATIONSHIP)
        End Function
    

        Public Sub New(ByVal animationInterface_ As Animation, ByVal sourceLayerInterface As AllBinaryLayer, ByVal weaponLayerCircularStaticPool As WeaponLayerCircularPool, ByVal total As Integer, ByVal weaponProperties_ As WeaponProperties, ByVal scoreableInterface_ As ScoreableInterface, ByVal relativeRelationship_ As RelativeRelationship)
            MyBase.New(animationInterface_, sourceLayerInterface, weaponProperties_, scoreableInterface_, relativeRelationship_)
            Me.jfields_StraightMultiProjectileWeaponPart()
        
        Me.f_total = total
        Me.f_weaponLayerCircularStaticPool = weaponLayerCircularStaticPool
        End Sub
    

        Public Overloads Overrides Sub processScore(ByVal allbinaryLayerManager_ As AllBinaryLayerManager, ByVal angle As Short, ByVal otherAngle As Short, ByVal weaponProperties_ As WeaponProperties, ByVal scoreableInterface_ As ScoreableInterface)
        Dim sourceLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim reducedWidth As Integer = ((sourceLayerInterface.getWidth() * 8) \ 10)
        Dim halfWidth As Integer = (reducedWidth >> 1)
        Dim x As Integer = Me.f_relativeRelationship.getX()
        Dim y As Integer = Me.f_relativeRelationship.getY()
        Dim sine As Long = 0L
        Dim beamX As Integer = 0
        Dim cosine As Long = 0L
        Dim beamY As Integer = 0
        Dim weaponLayer_ As WeaponLayer = Nothing
        Dim increment As Integer = reducedWidth \ (Me.f_total - 1)
        Dim [next] As Integer = -(halfWidth)
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_total
            sine = ([next] * Me.f_noDecimalTrigTable.sin(CInt(angle)))
            beamX = CInt((sine \ Me.f_noDecimalTrigTable.f_SCALE))
            cosine = ([next] * Me.f_noDecimalTrigTable.cos(CInt(angle)))
            beamY = -(CInt((cosine \ Me.f_noDecimalTrigTable.f_SCALE)))
            weaponLayer_ = Me.f_weaponLayerCircularStaticPool.getInstanceWeaponLayer(sourceLayerInterface, x + beamX, y + beamY, 0, CInt(angle), CInt(otherAngle), weaponProperties_, scoreableInterface_)
            allbinaryLayerManager_.append(weaponLayer_)
            [next] = [next] + increment
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

