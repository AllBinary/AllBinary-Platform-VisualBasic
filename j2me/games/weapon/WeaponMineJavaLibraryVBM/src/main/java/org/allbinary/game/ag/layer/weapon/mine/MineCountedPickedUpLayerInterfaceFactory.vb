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

    Public Class MineCountedPickedUpLayerInterfaceFactory
        Inherits CountedPickedUpLayerInterfaceFactory
        Public f_weaponLayerCircularStaticPool As WeaponLayerCircularPool
        Public f_weaponProperties As WeaponProperties
        Public f_smallIntegerSingletonFactory As SmallIntegerSingletonFactory
        Public Shared f_pickedUpLayerInterfaceFactoryInterface As PickedUpLayerInterfaceFactoryInterface

        Shared Sub New()
            MineCountedPickedUpLayerInterfaceFactory.f_pickedUpLayerInterfaceFactoryInterface = CountedPickedUpLayerInterfaceFactory.f_NULL_COUNTED_PICKUP_LAYER_FACTORY
        End Sub

        Private Sub jfields_MineCountedPickedUpLayerInterfaceFactory()
            Me.f_weaponLayerCircularStaticPool = MineLayerCircularStaticPool.getInstance()
            Me.f_weaponProperties = New WeaponProperties(-1L, -1L, 0, 8000, CShort(10))
            Me.f_smallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        End Sub
    

        Public Shared Overloads Sub init()
        MineCountedPickedUpLayerInterfaceFactory.f_pickedUpLayerInterfaceFactoryInterface = New MineCountedPickedUpLayerInterfaceFactory()
        End Sub
    

        Public Sub New()
            MyBase.New(PickedUpLayerTypeFactory.getInstance().f_MINE, IconLayerFactory.getInstance(FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().[get](MineWeaponResources.getInstance().f_DROP_ICON_RESOURCE).getInstance(0), 10, 10), FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().[get](MineWeaponResources.getInstance().f_DROP_RESOURCE).getInstance(0))
            Me.jfields_MineCountedPickedUpLayerInterfaceFactory()
        
        End Sub
    

        Public Shared Overloads Function getInstance() As PickedUpLayerInterfaceFactoryInterface
        Return MineCountedPickedUpLayerInterfaceFactory.f_pickedUpLayerInterfaceFactoryInterface
        End Function
    

        Public Overloads Overrides Function getTotal() As Integer
        Return 3
        End Function
    

        Public Overloads Overrides Function getNextInstance(ByVal hashtable_ As ABHashtable, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer) As AllBinaryLayer
        Dim sourceLayerInterface As AllBinaryLayer = CType(hashtable_.[get](CObj(Me.f_smallIntegerSingletonFactory.getAt(0))), AllBinaryLayer)
        Dim angle As Object = CObj(hashtable_.[get](CObj(Me.f_smallIntegerSingletonFactory.getAt(1))))
        Dim scoreableInterface_ As ScoreableInterface = CType(sourceLayerInterface, ScoreableInterface)
        Return Me.f_weaponLayerCircularStaticPool.getInstanceWeaponLayer(sourceLayerInterface, x, y, z, JR.intValue(angle), 0, Me.f_weaponProperties, scoreableInterface_)
        End Function
    End Class

End Namespace

