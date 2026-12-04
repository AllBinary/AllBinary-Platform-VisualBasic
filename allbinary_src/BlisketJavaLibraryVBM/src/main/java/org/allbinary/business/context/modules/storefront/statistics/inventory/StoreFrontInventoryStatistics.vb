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

    Public Class StoreFrontInventoryStatistics
        Implements StoreFrontInventoryStatisticsInterface
        Public f_totalNumberOfItems As Long
        Public f_totalInventorySaleValueMoney As Money
    

        Public Sub New(ByVal storeFrontInterface_ As StoreFrontInterface)
        Me.f_totalInventorySaleValueMoney = New Money()
        Dim inventoryEntityInterface_ As InventoryEntityInterface = InventoryEntityFactory.getInstance().getInventoryEntityInstance()
        Dim itemVector As BasicArrayList = inventoryEntityInterface_.getItems(storeFrontInterface_)
        Dim size As Integer = itemVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim itemInterface_ As ItemInterface = CType(itemVector.[get](index), ItemInterface)
            Dim numberInStock As Integer = JInteger.valueOf(itemInterface_.getNumber()).intValue()
            Me.f_totalNumberOfItems = Me.f_totalNumberOfItems + numberInStock
            Dim itemPriceMoney As Money = itemInterface_.getPrice()
            itemPriceMoney.multiply(numberInStock)
            Me.f_totalInventorySaleValueMoney.add(JR.toString(itemPriceMoney))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getNumber() As Object
        Return JR.boxLong(Me.f_totalNumberOfItems)
        End Function
    

        Public Overridable Overloads Function getTotal() As Money
        Return Me.f_totalInventorySaleValueMoney
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(StoreFrontInventoryStatisticsData.getInstance().f_NUMBEROFITEMS, JR.toString(Me.getNumber()))
        hashMap.put(StoreFrontInventoryStatisticsData.getInstance().f_TOTALVALUE, JR.toString(Me.getTotal()))
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return Nothing
        End Function

        Private Function jimpl_StoreFrontInventoryStatisticsInterface_getNumber_1() As Object Implements StoreFrontInventoryStatisticsInterface.getNumber
            Return Me.getNumber()
        End Function

        Private Function jimpl_StoreFrontInventoryStatisticsInterface_getTotal_2() As Money Implements StoreFrontInventoryStatisticsInterface.getTotal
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

