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

    Public Class MineLayerCircularStaticPool
        Public Shared f_WEAPON_LAYER_CIRCULAR_STATIC_POOL As WeaponLayerCircularPool

        Shared Sub New()
            MineLayerCircularStaticPool.f_WEAPON_LAYER_CIRCULAR_STATIC_POOL = New WeaponLayerCircularPool()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub init(ByVal viewPositionFactoryInterface_ As ViewPositionFactoryInterface)
        MineCountedPickedUpLayerInterfaceFactory.init()
        MineLayerCircularStaticPool.f_WEAPON_LAYER_CIRCULAR_STATIC_POOL.initAllBinaryLayerCircularPool(New MineLayerFactory(viewPositionFactoryInterface_), 20)
        End Sub
    

        Public Shared Overloads Function getInstance() As WeaponLayerCircularPool
        Return MineLayerCircularStaticPool.f_WEAPON_LAYER_CIRCULAR_STATIC_POOL
        End Function
    End Class

End Namespace

