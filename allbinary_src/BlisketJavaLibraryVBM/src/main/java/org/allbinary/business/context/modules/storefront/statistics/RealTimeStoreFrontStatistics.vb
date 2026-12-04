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

    Public Class RealTimeStoreFrontStatistics
        Implements StoreFrontStatisticsInterface
        Public f_storeFrontAdvertisementsStatisticsInterface As StoreFrontAdvertisementsStatisticsInterface
        Public f_storeFrontUsersStatisticsInterface As StoreFrontUsersStatisticsInterface
        Public f_storeFrontInventoryStatisticsInterface As StoreFrontInventoryStatisticsInterface
        Public f_storeFrontOrderHistoryStatisticsInterface As StoreFrontOrdersHistoryStatisticsInterface
    

        Public Sub New(ByVal storeFrontInterface_ As StoreFrontInterface)
        Me.f_storeFrontAdvertisementsStatisticsInterface = CType(New StoreFrontAdvertisementsStatistics(storeFrontInterface_), StoreFrontAdvertisementsStatisticsInterface)
        Me.f_storeFrontUsersStatisticsInterface = CType(New StoreFrontUsersStatistics(storeFrontInterface_), StoreFrontUsersStatisticsInterface)
        Me.f_storeFrontInventoryStatisticsInterface = CType(New StoreFrontInventoryStatistics(storeFrontInterface_), StoreFrontInventoryStatisticsInterface)
        Me.f_storeFrontOrderHistoryStatisticsInterface = CType(New StoreFrontOrdersHistoryStatistics(storeFrontInterface_), StoreFrontOrdersHistoryStatisticsInterface)
        End Sub
    

        Public Overridable Overloads Function getAdvertisements() As StoreFrontAdvertisementsStatisticsInterface
        Return Me.f_storeFrontAdvertisementsStatisticsInterface
        End Function
    

        Public Overridable Overloads Function getUsers() As StoreFrontUsersStatisticsInterface
        Return Me.f_storeFrontUsersStatisticsInterface
        End Function
    

        Public Overridable Overloads Function getInventory() As StoreFrontInventoryStatisticsInterface
        Return Me.f_storeFrontInventoryStatisticsInterface
        End Function
    

        Public Overridable Overloads Function getOrders() As StoreFrontOrdersHistoryStatisticsInterface
        Return Me.f_storeFrontOrderHistoryStatisticsInterface
        End Function

        Private Function jimpl_StoreFrontStatisticsInterface_getAdvertisements_1() As StoreFrontAdvertisementsStatisticsInterface Implements StoreFrontStatisticsInterface.getAdvertisements
            Return Me.getAdvertisements()
        End Function

        Private Function jimpl_StoreFrontStatisticsInterface_getUsers_2() As StoreFrontUsersStatisticsInterface Implements StoreFrontStatisticsInterface.getUsers
            Return Me.getUsers()
        End Function

        Private Function jimpl_StoreFrontStatisticsInterface_getInventory_3() As StoreFrontInventoryStatisticsInterface Implements StoreFrontStatisticsInterface.getInventory
            Return Me.getInventory()
        End Function

        Private Function jimpl_StoreFrontStatisticsInterface_getOrders_4() As StoreFrontOrdersHistoryStatisticsInterface Implements StoreFrontStatisticsInterface.getOrders
            Return Me.getOrders()
        End Function
    End Class

End Namespace

