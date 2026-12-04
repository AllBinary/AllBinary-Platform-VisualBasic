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

    Public Class StoreFrontOrdersHistoryStatistics
        Implements StoreFrontOrdersHistoryStatisticsInterface
        Public f_numberOfOrdersLong As Object
        Public f_subTotalMoney As Money
        Public f_shippingCostMoney As Money
        Public f_taxesMoney As Money
        Public f_totalMoney As Money
    

        Public Sub New(ByVal storeFrontInterface_ As StoreFrontInterface)
        Me.f_subTotalMoney = New Money()
        Me.f_shippingCostMoney = New Money()
        Me.f_taxesMoney = New Money()
        Me.f_totalMoney = New Money()
        Dim orderHistoryEntityInterface_ As OrderHistoryEntityInterface = OrderHistoryEntityFactory.getInstance()
        Dim orderHistoryInterfaceVector As BasicArrayList = orderHistoryEntityInterface_.getStoreOrders(storeFrontInterface_)
        Dim numberOfOrders As Long = 0
        Dim orderHistoryInterface_ As OrderHistoryInterface = Nothing
        Dim size As Integer = orderHistoryInterfaceVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            orderHistoryInterface_ = CType(orderHistoryInterfaceVector.[get](index), OrderHistoryInterface)
            numberOfOrders = numberOfOrders + 1
            Me.f_subTotalMoney.add(orderHistoryInterface_.getSubTotal())
            Me.f_shippingCostMoney.add(orderHistoryInterface_.getShippingCost())
            Me.f_taxesMoney.add(orderHistoryInterface_.getTaxes())
            Me.f_totalMoney.add(orderHistoryInterface_.getTotal())
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_numberOfOrdersLong = JR.boxLong(numberOfOrders)
        End Sub
    

        Public Overridable Overloads Function getNumberOfOrders() As Object
        Return Me.f_numberOfOrdersLong
        End Function
    

        Public Overridable Overloads Function getSubTotal() As Money
        Return Me.f_subTotalMoney
        End Function
    

        Public Overridable Overloads Function getShippingCost() As Money
        Return Me.f_shippingCostMoney
        End Function
    

        Public Overridable Overloads Function getTaxes() As Money
        Return Me.f_taxesMoney
        End Function
    

        Public Overridable Overloads Function getTotal() As Money
        Return Me.f_totalMoney
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim storeFrontOrdersHistoryStatisticsData_ As StoreFrontOrdersHistoryStatisticsData = StoreFrontOrdersHistoryStatisticsData.getInstance()
        hashMap.put(storeFrontOrdersHistoryStatisticsData_.f_NUMBEROFORDERS, JR.toString(Me.getNumberOfOrders()))
        hashMap.put(storeFrontOrdersHistoryStatisticsData_.f_SUBTOTAL, JR.toString(Me.getSubTotal()))
        hashMap.put(storeFrontOrdersHistoryStatisticsData_.f_SHIPPINGCOST, JR.toString(Me.getShippingCost()))
        hashMap.put(storeFrontOrdersHistoryStatisticsData_.f_TAXES, JR.toString(Me.getTaxes()))
        hashMap.put(storeFrontOrdersHistoryStatisticsData_.f_TOTAL, JR.toString(Me.getTotal()))
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return Nothing
        End Function

        Private Function jimpl_StoreFrontOrdersHistoryStatisticsInterface_getNumberOfOrders_1() As Object Implements StoreFrontOrdersHistoryStatisticsInterface.getNumberOfOrders
            Return Me.getNumberOfOrders()
        End Function

        Private Function jimpl_StoreFrontOrdersHistoryStatisticsInterface_getSubTotal_2() As Money Implements StoreFrontOrdersHistoryStatisticsInterface.getSubTotal
            Return Me.getSubTotal()
        End Function

        Private Function jimpl_StoreFrontOrdersHistoryStatisticsInterface_getShippingCost_3() As Money Implements StoreFrontOrdersHistoryStatisticsInterface.getShippingCost
            Return Me.getShippingCost()
        End Function

        Private Function jimpl_StoreFrontOrdersHistoryStatisticsInterface_getTaxes_4() As Money Implements StoreFrontOrdersHistoryStatisticsInterface.getTaxes
            Return Me.getTaxes()
        End Function

        Private Function jimpl_StoreFrontOrdersHistoryStatisticsInterface_getTotal_5() As Money Implements StoreFrontOrdersHistoryStatisticsInterface.getTotal
            Return Me.getTotal()
        End Function

        Private Function jimpl_TableMappingInterface_getKey_1() As Object Implements TableMappingInterface.getKey
            Return Me.getKey()
        End Function

        Private Function jimpl_TableMappingInterface_toVector_2() As BasicArrayList Implements TableMappingInterface.toVector
            Return Me.toVector()
        End Function

        Private Function jimpl_TableMappingInterface_toHashMap_3() As HashMap Implements TableMappingInterface.toHashMap
            Return Me.toHashMap()
        End Function
    End Class

End Namespace

