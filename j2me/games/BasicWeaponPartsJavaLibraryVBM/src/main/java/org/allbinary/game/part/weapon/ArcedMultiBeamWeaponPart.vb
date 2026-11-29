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

    Public Class ArcedMultiBeamWeaponPart
        Inherits BasicWeaponPart
        Public f_weaponLayerCircularStaticPool As WeaponLayerCircularPool
        Public f_total As Integer
        Public f_TOTAL_ANGLE As Integer

        Private Sub jfields_ArcedMultiBeamWeaponPart()
            Me.f_TOTAL_ANGLE = CInt(AngleFactory.getInstance().f_TOTAL_ANGLE)
        End Sub
    

        Public Sub New(ByVal animationInterface As Animation, ByVal sourceLayerInterface As AllBinaryLayer, ByVal weaponLayerCircularStaticPool As WeaponLayerCircularPool, ByVal total As Integer, ByVal weaponProperties As WeaponProperties, ByVal scoreableInterface As ScoreableInterface, ByVal relativeRelationship As RelativeRelationship)
            MyBase.New(animationInterface, sourceLayerInterface, weaponProperties, scoreableInterface, relativeRelationship)
            Me.jfields_ArcedMultiBeamWeaponPart()
        
        Me.f_total = total
        Me.f_weaponLayerCircularStaticPool = weaponLayerCircularStaticPool
        End Sub
    

        Public Overloads Overrides Sub processScore(ByVal allbinaryLayerManager As AllBinaryLayerManager, ByVal angle As Short, ByVal otherAngle As Short, ByVal weaponProperties As WeaponProperties, ByVal scoreableInterface As ScoreableInterface)
        Dim increment As Short = CShort(((Me.f_total - 1) \ Me.f_TOTAL_ANGLE))
        Dim minAngle As Short = CShort((CInt(angle) - ((CInt(increment) * Me.f_total) >> 1)))
        Dim [next] As Integer = 0
        Dim weaponLayer As WeaponLayer = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_total
            weaponLayer = Me.f_weaponLayerCircularStaticPool.getInstanceWeaponLayer(Me.getOwnerLayerInterface(), Me.f_relativeRelationship.getX(), Me.f_relativeRelationship.getY(), 0, (CInt(minAngle) + CInt(increment)), CInt(otherAngle), weaponProperties, scoreableInterface)
            allbinaryLayerManager.append(weaponLayer)
            [next] = [next] + increment
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

