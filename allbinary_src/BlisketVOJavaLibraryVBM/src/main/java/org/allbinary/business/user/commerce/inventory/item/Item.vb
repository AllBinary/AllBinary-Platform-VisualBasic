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

    Public Class Item
        Inherits BasicItem
        Implements OrderItemInterface
        Public f_group As String
        Public f_tax As String
        Public f_shippingType As String
        Public f_shippingCost As String
        Public f_shippedDate As String
        Public f_shippingAddress As StreetAddress
        Public f_special As String
    

        Public Sub New(ByVal itemHashMap As HashMap)
            MyBase.New(itemHashMap)
        
        Me.setData(itemHashMap)
        End Sub
    

        Public Sub New()
        Dim EMPTY As String = StringUtil.getInstance().f_EMPTY_STRING
        Me.f_group = EMPTY
        Me.f_tax = EMPTY
        Me.f_shippingType = EMPTY
        Me.f_shippingCost = EMPTY
        Me.f_shippingAddress = New StreetAddress()
        End Sub
    

        Public Overloads Sub setData(ByVal itemHashMap As HashMap)
        Me.f_group = CType(itemHashMap.[get](ShippingMethodData.f_GROUP), String)
        Me.f_tax = CType(itemHashMap.[get](OrderHistoryData.f_TAX), String)
        Me.f_shippingType = CType(itemHashMap.[get](ShippingMethodData.f_NAME), String)
        Me.f_shippingCost = CType(itemHashMap.[get](ShippingMethodData.f_COST), String)
        Me.f_shippedDate = CType(itemHashMap.[get](OrderHistoryData.f_SHIPPEDDATE), String)
        itemHashMap.put(StreetAddressData.f_NAME, itemHashMap.[get](ShippingAddressData.f_NAME))
        itemHashMap.put(StreetAddressData.f_STREET, itemHashMap.[get](ShippingAddressData.f_STREET))
        itemHashMap.put(StreetAddressData.f_CITY, itemHashMap.[get](ShippingAddressData.f_CITY))
        itemHashMap.put(StreetAddressData.f_STATE, itemHashMap.[get](ShippingAddressData.f_STATE))
        itemHashMap.put(StreetAddressData.f_CODE, itemHashMap.[get](ShippingAddressData.f_CODE))
        itemHashMap.put(StreetAddressData.f_COUNTRY, itemHashMap.[get](ShippingAddressData.f_COUNTRY))
        Me.f_shippingAddress = New StreetAddress(itemHashMap)
        End Sub
    

        Public Overridable Overloads Sub setGroup(ByVal value As String)
        Me.f_group = value
        End Sub
    

        Public Overridable Overloads Sub setTax(ByVal value As String)
        Me.f_tax = value
        End Sub
    

        Public Overridable Overloads Sub setShippingType(ByVal value As String)
        Me.f_shippingType = value
        End Sub
    

        Public Overridable Overloads Sub setShippingCost(ByVal value As String)
        Me.f_shippingCost = value
        End Sub
    

        Public Overridable Overloads Sub setShippingAddress(ByVal value As StreetAddress)
        Me.f_shippingAddress = value
        End Sub
    

        Public Overridable Overloads Sub setSpecial(ByVal value As String)
        Me.f_special = value
        End Sub
    

        Public Overridable Overloads Function getGroup() As String
        Return Me.f_group
        End Function
    

        Public Overridable Overloads Function getTax() As String
        Return Me.f_tax
        End Function
    

        Public Overridable Overloads Function getShippingType() As String
        Return Me.f_shippingType
        End Function
    

        Public Overridable Overloads Function getShippingCost() As String
        Return Me.f_shippingCost
        End Function
    

        Public Overridable Overloads Function getShippingAddress() As StreetAddress
        Return Me.f_shippingAddress
        End Function
    

        Public Overridable Overloads Function getSpecial() As String
        Return Me.f_special
        End Function
    

        Public Overloads Overrides Function toHashMap() As HashMap
        Dim hashMap As HashMap = MyBase.toHashMap()
        hashMap.put(ShippingMethodData.f_GROUP, Me.f_group)
        hashMap.put(OrderHistoryData.f_TAX, Me.f_tax)
        hashMap.put(ShippingMethodData.f_NAME, Me.f_shippingType)
        hashMap.put(ShippingMethodData.f_COST, Me.f_shippingCost)
        hashMap.put(OrderHistoryData.f_SHIPPEDDATE, Me.f_shippedDate)
        hashMap.put(EntryData.getInstance().f_SPECIAL, Me.f_special)
        Return hashMap
        End Function

        Private Sub jimpl_OrderItemInterface_setGroup_1(ByVal jp0 As String) Implements OrderItemInterface.setGroup
            Me.setGroup(jp0)
        End Sub

        Private Sub jimpl_OrderItemInterface_setTax_2(ByVal jp0 As String) Implements OrderItemInterface.setTax
            Me.setTax(jp0)
        End Sub

        Private Sub jimpl_OrderItemInterface_setShippingType_3(ByVal jp0 As String) Implements OrderItemInterface.setShippingType
            Me.setShippingType(jp0)
        End Sub

        Private Sub jimpl_OrderItemInterface_setShippingCost_4(ByVal jp0 As String) Implements OrderItemInterface.setShippingCost
            Me.setShippingCost(jp0)
        End Sub

        Private Sub jimpl_OrderItemInterface_setShippingAddress_5(ByVal jp0 As StreetAddress) Implements OrderItemInterface.setShippingAddress
            Me.setShippingAddress(jp0)
        End Sub

        Private Sub jimpl_OrderItemInterface_setSpecial_6(ByVal jp0 As String) Implements OrderItemInterface.setSpecial
            Me.setSpecial(jp0)
        End Sub

        Private Function jimpl_OrderItemInterface_getGroup_7() As String Implements OrderItemInterface.getGroup
            Return Me.getGroup()
        End Function

        Private Function jimpl_OrderItemInterface_getTax_8() As String Implements OrderItemInterface.getTax
            Return Me.getTax()
        End Function

        Private Function jimpl_OrderItemInterface_getShippingType_9() As String Implements OrderItemInterface.getShippingType
            Return Me.getShippingType()
        End Function

        Private Function jimpl_OrderItemInterface_getShippingCost_10() As String Implements OrderItemInterface.getShippingCost
            Return Me.getShippingCost()
        End Function

        Private Function jimpl_OrderItemInterface_getShippingAddress_11() As StreetAddress Implements OrderItemInterface.getShippingAddress
            Return Me.getShippingAddress()
        End Function

        Private Function jimpl_OrderItemInterface_getSpecial_12() As String Implements OrderItemInterface.getSpecial
            Return Me.getSpecial()
        End Function

        Private Sub jimpl_ItemInterface_setId_1(ByVal jp0 As String) Implements ItemInterface.setId
            Me.setId(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setNumber_2(ByVal jp0 As String) Implements ItemInterface.setNumber
            Me.setNumber(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setInBaskets_3(ByVal jp0 As String) Implements ItemInterface.setInBaskets
            Me.setInBaskets(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setWeight_4(ByVal jp0 As String) Implements ItemInterface.setWeight
            Me.setWeight(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setEnabled_5(ByVal jp0 As String) Implements ItemInterface.setEnabled
            Me.setEnabled(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setNewOrUsed_6(ByVal jp0 As String) Implements ItemInterface.setNewOrUsed
            Me.setNewOrUsed(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setSummary_7(ByVal jp0 As String) Implements ItemInterface.setSummary
            Me.setSummary(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setDistributor_8(ByVal jp0 As String) Implements ItemInterface.setDistributor
            Me.setDistributor(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setIdUsedByDistributor_9(ByVal jp0 As String) Implements ItemInterface.setIdUsedByDistributor
            Me.setIdUsedByDistributor(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setProducedBy_10(ByVal jp0 As String) Implements ItemInterface.setProducedBy
            Me.setProducedBy(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setProductionDate_11(ByVal jp0 As String) Implements ItemInterface.setProductionDate
            Me.setProductionDate(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setStartProductionDate_12(ByVal jp0 As String) Implements ItemInterface.setStartProductionDate
            Me.setStartProductionDate(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setDescription_13(ByVal jp0 As String) Implements ItemInterface.setDescription
            Me.setDescription(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setKeywords_14(ByVal jp0 As String) Implements ItemInterface.setKeywords
            Me.setKeywords(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setCategory_15(ByVal jp0 As String) Implements ItemInterface.setCategory
            Me.setCategory(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setType_16(ByVal jp0 As String) Implements ItemInterface.setType
            Me.setType(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setSmallImage_17(ByVal jp0 As String) Implements ItemInterface.setSmallImage
            Me.setSmallImage(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setMediumImage_18(ByVal jp0 As String) Implements ItemInterface.setMediumImage
            Me.setMediumImage(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setLargeImage_19(ByVal jp0 As String) Implements ItemInterface.setLargeImage
            Me.setLargeImage(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setTimeEntered_20(ByVal jp0 As String) Implements ItemInterface.setTimeEntered
            Me.setTimeEntered(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setLastModified_21(ByVal jp0 As String) Implements ItemInterface.setLastModified
            Me.setLastModified(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setPrice_22(ByVal jp0 As Money) Implements ItemInterface.setPrice
            Me.setPrice(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setComment_23(ByVal jp0 As String) Implements ItemInterface.setComment
            Me.setComment(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setCustoms_24(ByVal jp0 As String) Implements ItemInterface.setCustoms
            Me.setCustoms(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setDownloads_25(ByVal jp0 As String) Implements ItemInterface.setDownloads
            Me.setDownloads(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setGroups_26(ByVal jp0 As String) Implements ItemInterface.setGroups
            Me.setGroups(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setOptions_27(ByVal jp0 As String) Implements ItemInterface.setOptions
            Me.setOptions(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setPermissions_28(ByVal jp0 As String) Implements ItemInterface.setPermissions
            Me.setPermissions(jp0)
        End Sub

        Private Sub jimpl_ItemInterface_setSpecials_29(ByVal jp0 As String) Implements ItemInterface.setSpecials
            Me.setSpecials(jp0)
        End Sub

        Private Function jimpl_ItemInterface_getId_30() As String Implements ItemInterface.getId
            Return Me.getId()
        End Function

        Private Function jimpl_ItemInterface_getNumber_31() As String Implements ItemInterface.getNumber
            Return Me.getNumber()
        End Function

        Private Function jimpl_ItemInterface_getInBaskets_32() As String Implements ItemInterface.getInBaskets
            Return Me.getInBaskets()
        End Function

        Private Function jimpl_ItemInterface_getWeight_33() As String Implements ItemInterface.getWeight
            Return Me.getWeight()
        End Function

        Private Function jimpl_ItemInterface_getEnabled_34() As String Implements ItemInterface.getEnabled
            Return Me.getEnabled()
        End Function

        Private Function jimpl_ItemInterface_getNewOrUsed_35() As String Implements ItemInterface.getNewOrUsed
            Return Me.getNewOrUsed()
        End Function

        Private Function jimpl_ItemInterface_getSummary_36() As String Implements ItemInterface.getSummary
            Return Me.getSummary()
        End Function

        Private Function jimpl_ItemInterface_getDistributor_37() As String Implements ItemInterface.getDistributor
            Return Me.getDistributor()
        End Function

        Private Function jimpl_ItemInterface_getIdUsedByDistributor_38() As String Implements ItemInterface.getIdUsedByDistributor
            Return Me.getIdUsedByDistributor()
        End Function

        Private Function jimpl_ItemInterface_getProducedBy_39() As String Implements ItemInterface.getProducedBy
            Return Me.getProducedBy()
        End Function

        Private Function jimpl_ItemInterface_getProductionDate_40() As String Implements ItemInterface.getProductionDate
            Return Me.getProductionDate()
        End Function

        Private Function jimpl_ItemInterface_getStartProductionDate_41() As String Implements ItemInterface.getStartProductionDate
            Return Me.getStartProductionDate()
        End Function

        Private Function jimpl_ItemInterface_getDescription_42() As String Implements ItemInterface.getDescription
            Return Me.getDescription()
        End Function

        Private Function jimpl_ItemInterface_getKeywords_43() As String Implements ItemInterface.getKeywords
            Return Me.getKeywords()
        End Function

        Private Function jimpl_ItemInterface_getCategory_44() As String Implements ItemInterface.getCategory
            Return Me.getCategory()
        End Function

        Private Function jimpl_ItemInterface_getType_45() As String Implements ItemInterface.[getType]
            Return Me.[getType]()
        End Function

        Private Function jimpl_ItemInterface_getSmallImage_46() As String Implements ItemInterface.getSmallImage
            Return Me.getSmallImage()
        End Function

        Private Function jimpl_ItemInterface_getMediumImage_47() As String Implements ItemInterface.getMediumImage
            Return Me.getMediumImage()
        End Function

        Private Function jimpl_ItemInterface_getLargeImage_48() As String Implements ItemInterface.getLargeImage
            Return Me.getLargeImage()
        End Function

        Private Function jimpl_ItemInterface_getTimeEntered_49() As String Implements ItemInterface.getTimeEntered
            Return Me.getTimeEntered()
        End Function

        Private Function jimpl_ItemInterface_getLastModified_50() As String Implements ItemInterface.getLastModified
            Return Me.getLastModified()
        End Function

        Private Function jimpl_ItemInterface_getPrice_51() As Money Implements ItemInterface.getPrice
            Return Me.getPrice()
        End Function

        Private Function jimpl_ItemInterface_getComment_52() As String Implements ItemInterface.getComment
            Return Me.getComment()
        End Function

        Private Function jimpl_ItemInterface_getCustoms_53() As String Implements ItemInterface.getCustoms
            Return Me.getCustoms()
        End Function

        Private Function jimpl_ItemInterface_getDownloads_54() As String Implements ItemInterface.getDownloads
            Return Me.getDownloads()
        End Function

        Private Function jimpl_ItemInterface_getGroups_55() As String Implements ItemInterface.getGroups
            Return Me.getGroups()
        End Function

        Private Function jimpl_ItemInterface_getOptions_56() As String Implements ItemInterface.getOptions
            Return Me.getOptions()
        End Function

        Private Function jimpl_ItemInterface_getPermissions_57() As String Implements ItemInterface.getPermissions
            Return Me.getPermissions()
        End Function

        Private Function jimpl_ItemInterface_getSpecials_58() As String Implements ItemInterface.getSpecials
            Return Me.getSpecials()
        End Function

        Private Function jimpl_ItemInterface_getTotal_59() As Money Implements ItemInterface.getTotal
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

