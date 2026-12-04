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

    Public Class Basket
        Implements BasketInterface, Serializable
        Public f_items As HashMap

        Private Sub jfields_Basket()
            Me.f_items = StdUtil.getInstance().createHashMap()
        End Sub
    

        Public Sub New()
            Me.jfields_Basket()
        End Sub
    

        Public Overridable Overloads Sub addItem(ByVal id_ As String, ByVal num As String)
        If Me.f_items.containsKey(id_) Then
            Dim oldNumStr As String = JString.newString(CType(Me.f_items.[get](id_), String))
            Dim oldNumInt As Object = JInteger.valueOf(oldNumStr)
            Dim numInt As Object = JInteger.valueOf(num)
            Dim newNumInt As Object = JR.boxInteger(JR.intValue(oldNumInt) + JR.intValue(numInt))
            Me.f_items.put(id_, JR.toString(newNumInt))
        Else
            Me.f_items.put(id_, num)
        End If
        End Sub
    

        Public Overridable Overloads Sub removeItem(ByVal id_ As String)
        Me.f_items.remove(id_)
        End Sub
    

        Public Overridable Overloads Sub adjustItem(ByVal id_ As String, ByVal num As String)
        If JInteger.valueOf(num).intValue() > 0 Then
            Me.f_items.put(id_, num)
        Else
            Me.f_items.remove(id_)
        End If
        End Sub
    

        Public Overridable Overloads Function getTotalWeight() As String
        Dim itemsAndNumberInBasket As HashMap = Me.getItems()
        Dim totalWeight As Money = New Money()
        If itemsAndNumberInBasket.size() > 0 Then
            Dim items As [Set] = itemsAndNumberInBasket.keySet()
            Dim product As String = Nothing
            Dim weightFloat As Object = Nothing
            Dim itemArray As Object() = items.toArray()
            Dim size As Integer = itemArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                product = JString.newString(CType(itemArray(index), String))
                weightFloat = JR.boxFloat(New InventoryEntity().getWeight(product))
                weightFloat = JR.boxFloat(JR.floatValue(Me.getNumberOf(product)) * JR.floatValue(weightFloat))
                totalWeight.add(JR.toString(weightFloat))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        Return JR.toString(totalWeight)
        End Function
    

        Public Overridable Overloads Function getNumberOfItems() As Object
        Return JR.boxInteger(Me.f_items.size())
        End Function
    

        Public Overridable Overloads Function getIds() As [Set]
        Dim [set] As [Set] = Me.f_items.keySet()
        Return [set]
        End Function
    

        Public Overridable Overloads Function getItems() As HashMap
        Return Me.f_items
        End Function
    

        Public Overridable Overloads Function getNumberOf(ByVal product As String) As Object
        Dim numStr As String = CType(Me.f_items.[get](product), String)
        Return JInteger.valueOf(numStr)
        End Function
    

        Public Overridable Overloads Function getSubTotal() As Money
        Dim itemsAndNumberInBasket As HashMap = Me.getItems()
        Dim subTotal As Money = New Money()
        If itemsAndNumberInBasket.size() > 0 Then
            Dim items As [Set] = itemsAndNumberInBasket.keySet()
            Dim inventoryEntityFactory_ As InventoryEntityFactory = InventoryEntityFactory.getInstance()
            Dim inventoryEntity_ As InventoryEntity = CType(inventoryEntityFactory_.getInventoryEntityInstance(), InventoryEntity)
            Dim itemArray As Object() = items.toArray()
            Dim size As Integer = itemArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim product As String = JString.newString(CType(itemArray(index), String))
                Dim itemInterface_ As ItemInterface = inventoryEntity_.getItem(product)
                Dim productTotal As Money = itemInterface_.getPrice()
                productTotal.multiply(JR.intValue(Me.getNumberOf(product)))
                subTotal.add(JR.toString(productTotal))
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
        End If
        Return subTotal
        End Function

        Private Sub jimpl_BasketInterface_addItem_1(ByVal jp0 As String, ByVal jp1 As String) Implements BasketInterface.addItem
            Me.addItem(jp0, jp1)
        End Sub

        Private Sub jimpl_BasketInterface_removeItem_2(ByVal jp0 As String) Implements BasketInterface.removeItem
            Me.removeItem(jp0)
        End Sub

        Private Sub jimpl_BasketInterface_adjustItem_3(ByVal jp0 As String, ByVal jp1 As String) Implements BasketInterface.adjustItem
            Me.adjustItem(jp0, jp1)
        End Sub

        Private Function jimpl_BasketInterface_getTotalWeight_4() As String Implements BasketInterface.getTotalWeight
            Return Me.getTotalWeight()
        End Function

        Private Function jimpl_BasketInterface_getNumberOfItems_5() As Object Implements BasketInterface.getNumberOfItems
            Return Me.getNumberOfItems()
        End Function

        Private Function jimpl_BasketInterface_getIds_6() As [Set] Implements BasketInterface.getIds
            Return Me.getIds()
        End Function

        Private Function jimpl_BasketInterface_getItems_7() As HashMap Implements BasketInterface.getItems
            Return Me.getItems()
        End Function

        Private Function jimpl_BasketInterface_getNumberOf_8(ByVal jp0 As String) As Object Implements BasketInterface.getNumberOf
            Return Me.getNumberOf(jp0)
        End Function

        Private Function jimpl_BasketInterface_getSubTotal_9() As Money Implements BasketInterface.getSubTotal
            Return Me.getSubTotal()
        End Function
    End Class

End Namespace

