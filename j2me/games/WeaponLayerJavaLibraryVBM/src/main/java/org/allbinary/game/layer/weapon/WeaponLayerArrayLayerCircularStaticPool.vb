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

    Public Class WeaponLayerArrayLayerCircularStaticPool
        Public f_MAX As Integer
        Public f_circularIndexUtil As CircularIndexUtil
        Public f_WEAPONLAYER_ARRAY As WeaponLayer()()
        Public f_TWO_WEAPONLAYER_ARRAY As WeaponLayer()()
        Public f_THREE_WEAPONLAYER_ARRAY As WeaponLayer()()
        Public Shared f_instance As WeaponLayerArrayLayerCircularStaticPool

        Shared Sub New()
            WeaponLayerArrayLayerCircularStaticPool.f_instance = New WeaponLayerArrayLayerCircularStaticPool()
        End Sub

        Public Sub New()
            Me.jfields_WeaponLayerArrayLayerCircularStaticPool()
        End Sub

        Private Sub jfields_WeaponLayerArrayLayerCircularStaticPool()
            Me.f_MAX = 5
            Me.f_circularIndexUtil = CircularIndexUtil.createInstance(Me.f_MAX)
            Me.f_WEAPONLAYER_ARRAY = New WeaponLayer((Me.f_MAX * 2) - 1)() {}
            Me.f_TWO_WEAPONLAYER_ARRAY = New WeaponLayer((Me.f_MAX) - 1)() {}
            Me.f_THREE_WEAPONLAYER_ARRAY = New WeaponLayer((Me.f_MAX) - 1)() {}
        End Sub
    

        Public Shared Overloads Function getInstance() As WeaponLayerArrayLayerCircularStaticPool
        Return WeaponLayerArrayLayerCircularStaticPool.f_instance
        End Function
    

        Public Overridable Overloads Sub init()
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_MAX
            Me.f_WEAPONLAYER_ARRAY(index) = New WeaponLayer((1) - 1) {}
            Me.f_TWO_WEAPONLAYER_ARRAY(index) = New WeaponLayer((2) - 1) {}
            Me.f_THREE_WEAPONLAYER_ARRAY(index) = New WeaponLayer((3) - 1) {}
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_WEAPONLAYER_ARRAY = Me.f_WEAPONLAYER_ARRAY
        Me.f_TWO_WEAPONLAYER_ARRAY = Me.f_TWO_WEAPONLAYER_ARRAY
        Me.f_THREE_WEAPONLAYER_ARRAY = Me.f_THREE_WEAPONLAYER_ARRAY
        End Sub
    

        Public Overloads Function getWeaponLayerArrays(ByVal size As Integer) As WeaponLayer()()
        If size = 1 Then
            Return Me.f_WEAPONLAYER_ARRAY
        ElseIf size = 2 Then
            Return Me.f_TWO_WEAPONLAYER_ARRAY
        ElseIf size = 3 Then
            Return Me.f_THREE_WEAPONLAYER_ARRAY
        End If
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getInstanceArray(ByVal size As Integer) As WeaponLayer()
        Dim weaponLayerArray As WeaponLayer() = Me.getWeaponLayerArrays(size)(Me.f_circularIndexUtil.getIndex())
        Me.f_circularIndexUtil.[next]()
        Return weaponLayerArray
        End Function
    End Class

End Namespace

