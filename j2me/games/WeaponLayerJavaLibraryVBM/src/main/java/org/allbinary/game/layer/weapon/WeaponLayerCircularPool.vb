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

    Public Class WeaponLayerCircularPool
        Inherits AllBinaryLayerCircularPool
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstanceWeaponLayer(ByVal sourceLayerInterface As AllBinaryLayer, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer, ByVal angle As Integer, ByVal otherAngle As Integer, ByVal weaponProperties_ As WeaponProperties, ByVal scoreable As ScoreableInterface) As WeaponLayer
        Dim weaponLayer_ As WeaponLayer = CType(MyBase.getNextInstance(), WeaponLayer)
        weaponLayer_.initXYZ(x, y, z)
        weaponLayer_.init(sourceLayerInterface, angle, otherAngle, weaponProperties_, scoreable)
        Return weaponLayer_
        End Function
    End Class

End Namespace

