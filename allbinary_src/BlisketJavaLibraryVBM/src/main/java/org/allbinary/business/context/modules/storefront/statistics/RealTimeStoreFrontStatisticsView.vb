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

    Public Class RealTimeStoreFrontStatisticsView
        Implements DomNodeInterface
        Public f_storeFrontStatisticsInterface As StoreFrontStatisticsInterface
        Public f_userRole As UserRole
    

        Public Sub New(ByVal storeFrontStatisticsInterface As StoreFrontStatisticsInterface, ByVal userRole As UserRole)
        Me.f_storeFrontStatisticsInterface = storeFrontStatisticsInterface
        Me.f_userRole = userRole
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document As Document) As Node
        Dim node As Node = document.createElement(StoreFrontStatisticsData.getInstance().f_NAME)
        Dim storeFrontAdvertisementsStatisticsInterface As StoreFrontAdvertisementsStatisticsInterface = Me.f_storeFrontStatisticsInterface.getAdvertisements()
        Dim storeFrontAdvertisementsStatisticsDomNodeInterface As DomNodeInterface = New StoreFrontAdvertisementsStatisticsView(storeFrontAdvertisementsStatisticsInterface)
        node.appendChild(storeFrontAdvertisementsStatisticsDomNodeInterface.toXmlNode(document))
        Dim storeFrontInventoryStatisticsInterface As StoreFrontInventoryStatisticsInterface = Me.f_storeFrontStatisticsInterface.getInventory()
        Dim storeFrontInventoryStatisticsDomNodeInterface As DomNodeInterface = New StoreFrontInventoryStatisticsView(storeFrontInventoryStatisticsInterface)
        node.appendChild(storeFrontInventoryStatisticsDomNodeInterface.toXmlNode(document))
        Dim storeFrontOrdersHistoryStatisticsInterface As StoreFrontOrdersHistoryStatisticsInterface = Me.f_storeFrontStatisticsInterface.getOrders()
        Dim storeFrontOrdersHistoryStatisticsDomNodeInterface As DomNodeInterface = New StoreFrontOrdersHistoryStatisticsView(storeFrontOrdersHistoryStatisticsInterface)
        node.appendChild(storeFrontOrdersHistoryStatisticsDomNodeInterface.toXmlNode(document))
        If JR.same(Me.f_userRole, UserRoleFactory.getInstance().f_ADMINISTRATOR) Then
            Dim storeFrontUsersStatisticsInterface As StoreFrontUsersStatisticsInterface = Me.f_storeFrontStatisticsInterface.getUsers()
            Dim storeFrontUsersStatisticsDomNodeInterface As DomNodeInterface = New StoreFrontUsersStatisticsView(storeFrontUsersStatisticsInterface)
            node.appendChild(storeFrontUsersStatisticsDomNodeInterface.toXmlNode(document))
        End If
        Return node
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

