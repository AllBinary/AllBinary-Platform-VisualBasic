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

    Public Class BasicItem
        Implements ItemInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_basicItemData As BasicItemData
        Public f_itemId As String
        Public f_number As String
        Public f_inBaskets As String
        Public f_weight As String
        Public f_enabled As String
        Public f_newOrUsed As String
        Public f_summary As String
        Public f_distributor As String
        Public f_idUsedByDistributor As String
        Public f_producedBy As String
        Public f_productionDate As String
        Public f_startProductionDate As String
        Public f_description As String
        Public f_keywords As String
        Public f_category As String
        Public f_type As String
        Public f_smallImage As String
        Public f_mediumImage As String
        Public f_largeImage As String
        Public f_price As Money
        Public f_comment As String
        Public f_customs As String
        Public f_downloads As String
        Public f_groups As String
        Public f_options As String
        Public f_permissions As String
        Public f_specials As String
        Public f_downloadable As Boolean
        Public f_timeEntered As String
        Public f_lastModified As String

        Private Sub jfields_BasicItem()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal itemHashMap As HashMap)
            Me.jfields_BasicItem()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "Constructor(HashMap)")
        End If
        Me.f_itemId = CType(itemHashMap.[get](Me.f_basicItemData.f_ID), String)
        Me.f_number = CType(itemHashMap.[get](Me.f_basicItemData.f_NUMBER), String)
        Me.f_inBaskets = CType(itemHashMap.[get](Me.f_basicItemData.f_INBASKETS), String)
        Me.f_weight = CType(itemHashMap.[get](Me.f_basicItemData.f_WEIGHT), String)
        Me.f_enabled = CType(itemHashMap.[get](EntryData.getInstance().f_ENABLE), String)
        Me.f_newOrUsed = CType(itemHashMap.[get](Me.f_basicItemData.f_NEWORUSED), String)
        Me.f_summary = CType(itemHashMap.[get](Me.f_basicItemData.f_SUMMARY), String)
        Me.f_distributor = CType(itemHashMap.[get](Me.f_basicItemData.f_DISTRIBUTOR), String)
        Me.f_idUsedByDistributor = CType(itemHashMap.[get](Me.f_basicItemData.f_IDUSEDBYDISTRIBUTOR), String)
        Me.f_producedBy = CType(itemHashMap.[get](Me.f_basicItemData.f_PRODUCEDBY), String)
        Me.f_productionDate = CType(itemHashMap.[get](Me.f_basicItemData.f_PRODUCTIONDATE), String)
        Me.f_startProductionDate = CType(itemHashMap.[get](Me.f_basicItemData.f_STARTPRODUCTIONDATE), String)
        Me.f_description = CType(itemHashMap.[get](Me.f_basicItemData.f_DESCRIPTION), String)
        Me.f_keywords = CType(itemHashMap.[get](Me.f_basicItemData.f_KEYWORDS), String)
        Me.f_category = CType(itemHashMap.[get](Me.f_basicItemData.f_CATEGORY), String)
        Me.f_type = CType(itemHashMap.[get](Me.f_basicItemData.f_TYPE), String)
        Me.f_smallImage = CType(itemHashMap.[get](Me.f_basicItemData.f_SMALLIMAGE), String)
        Me.f_mediumImage = CType(itemHashMap.[get](Me.f_basicItemData.f_MEDIUMIMAGE), String)
        Me.f_largeImage = CType(itemHashMap.[get](Me.f_basicItemData.f_LARGEIMAGE), String)
        Me.f_timeEntered = CType(itemHashMap.[get](EntryData.getInstance().f_TIMECREATED), String)
        Me.f_lastModified = CType(itemHashMap.[get](EntryData.getInstance().f_LASTMODIFIED), String)
        Me.f_price = New Money(CType(itemHashMap.[get](Me.f_basicItemData.f_PRICE), String))
        Me.f_comment = CType(itemHashMap.[get](Me.f_basicItemData.f_COMMENT), String)
        Me.f_customs = CType(itemHashMap.[get](Me.f_basicItemData.f_CUSTOMS), String)
        Me.setDownloads(CType(itemHashMap.[get](Me.f_basicItemData.f_DOWNLOADS), String))
        Me.f_groups = CType(itemHashMap.[get](Me.f_basicItemData.f_GROUPS), String)
        Me.f_options = CType(itemHashMap.[get](Me.f_basicItemData.f_OPTIONS), String)
        Me.f_permissions = CType(itemHashMap.[get](Me.f_basicItemData.f_PERMISSIONS), String)
        Me.f_specials = CType(itemHashMap.[get](Me.f_basicItemData.f_SPECIALS), String)
        End Sub
    

        Public Sub New()
            Me.jfields_BasicItem()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Dim EMPTY As String = StringUtil.getInstance().f_EMPTY_STRING
        Me.f_itemId = New ProductIdGenerator().getNext()
        Me.f_number = CommonPhoneStrings.getInstance().f_ZERO
        Me.f_inBaskets = EMPTY
        Me.f_weight = EMPTY
        Me.f_enabled = EMPTY
        Me.f_newOrUsed = EMPTY
        Me.f_summary = EMPTY
        Me.f_distributor = EMPTY
        Me.f_idUsedByDistributor = EMPTY
        Me.f_producedBy = EMPTY
        Me.f_productionDate = EMPTY
        Me.f_startProductionDate = EMPTY
        Me.f_description = EMPTY
        Me.f_keywords = EMPTY
        Me.f_category = EMPTY
        Me.f_type = EMPTY
        Me.f_smallImage = EMPTY
        Me.f_mediumImage = EMPTY
        Me.f_largeImage = EMPTY
        Me.f_timeEntered = EMPTY
        Me.f_lastModified = EMPTY
        Me.f_price = New Money()
        Me.f_comment = EMPTY
        Me.f_customs = EMPTY
        Me.setDownloads(EMPTY)
        Me.f_groups = EMPTY
        Me.f_options = EMPTY
        Me.f_permissions = EMPTY
        Me.f_specials = EMPTY
        End Sub
    

        Public Overridable Overloads Sub setId(ByVal itemId As String)
        Me.f_itemId = itemId
        End Sub
    

        Public Overridable Overloads Sub setNumber(ByVal number As String)
        Me.f_number = number
        End Sub
    

        Public Overridable Overloads Sub setInBaskets(ByVal value As String)
        Me.f_inBaskets = value
        End Sub
    

        Public Overridable Overloads Sub setWeight(ByVal value As String)
        Me.f_weight = value
        End Sub
    

        Public Overridable Overloads Sub setNewOrUsed(ByVal value As String)
        Me.f_newOrUsed = value
        End Sub
    

        Public Overridable Overloads Sub setSummary(ByVal value As String)
        Me.f_summary = value
        End Sub
    

        Public Overridable Overloads Sub setDistributor(ByVal value As String)
        Me.f_distributor = value
        End Sub
    

        Public Overridable Overloads Sub setIdUsedByDistributor(ByVal value As String)
        Me.f_idUsedByDistributor = value
        End Sub
    

        Public Overridable Overloads Sub setProducedBy(ByVal value As String)
        Me.f_producedBy = value
        End Sub
    

        Public Overridable Overloads Sub setProductionDate(ByVal value As String)
        Me.f_productionDate = value
        End Sub
    

        Public Overridable Overloads Sub setStartProductionDate(ByVal value As String)
        Me.f_startProductionDate = value
        End Sub
    

        Public Overridable Overloads Sub setDescription(ByVal value As String)
        Me.f_description = value
        End Sub
    

        Public Overridable Overloads Sub setKeywords(ByVal value As String)
        Me.f_keywords = value
        End Sub
    

        Public Overridable Overloads Sub setCategory(ByVal value As String)
        Me.f_category = value
        End Sub
    

        Public Overridable Overloads Sub setType(ByVal value As String)
        Me.f_type = value
        End Sub
    

        Public Overridable Overloads Sub setSmallImage(ByVal value As String)
        Me.f_smallImage = value
        End Sub
    

        Public Overridable Overloads Sub setMediumImage(ByVal value As String)
        Me.f_mediumImage = value
        End Sub
    

        Public Overridable Overloads Sub setLargeImage(ByVal value As String)
        Me.f_largeImage = value
        End Sub
    

        Public Overridable Overloads Sub setTimeEntered(ByVal value As String)
        Me.f_timeEntered = value
        End Sub
    

        Public Overridable Overloads Sub setLastModified(ByVal value As String)
        Me.f_lastModified = value
        End Sub
    

        Public Overridable Overloads Sub setPrice(ByVal value As Money)
        Me.f_price = value
        End Sub
    

        Public Overridable Overloads Sub setComment(ByVal value As String)
        Me.f_comment = value
        End Sub
    

        Public Overridable Overloads Sub setCustoms(ByVal value As String)
        Me.f_customs = value
        End Sub
    

        Public Overridable Overloads Sub setDownloads(ByVal value As String)
        Me.f_downloads = value
        If Not (StringValidationUtil.getInstance().isEmpty(Me.f_downloads)) Then
            Dim downloadInteger As Object = JInteger.valueOf(Me.f_downloads)
            If JR.intValue(downloadInteger) <> 0 Then
                Me.setDownloadable(True)
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub setGroups(ByVal value As String)
        Me.f_groups = value
        End Sub
    

        Public Overridable Overloads Sub setOptions(ByVal value As String)
        Me.f_options = value
        End Sub
    

        Public Overridable Overloads Sub setPermissions(ByVal value As String)
        Me.f_permissions = value
        End Sub
    

        Public Overridable Overloads Sub setSpecials(ByVal value As String)
        Me.f_specials = value
        End Sub
    

        Public Overridable Overloads Sub setEnabled(ByVal value As String)
        Me.f_enabled = value
        End Sub
    

        Public Overridable Overloads Function getId() As String
        Return Me.f_itemId
        End Function
    

        Public Overridable Overloads Function getNumber() As String
        Return Me.f_number
        End Function
    

        Public Overridable Overloads Function getInBaskets() As String
        Return Me.f_inBaskets
        End Function
    

        Public Overridable Overloads Function getWeight() As String
        Return Me.f_weight
        End Function
    

        Public Overridable Overloads Function getNewOrUsed() As String
        Return Me.f_newOrUsed
        End Function
    

        Public Overridable Overloads Function getSummary() As String
        Return Me.f_summary
        End Function
    

        Public Overridable Overloads Function getDistributor() As String
        Return Me.f_distributor
        End Function
    

        Public Overridable Overloads Function getIdUsedByDistributor() As String
        Return Me.f_idUsedByDistributor
        End Function
    

        Public Overridable Overloads Function getProducedBy() As String
        Return Me.f_producedBy
        End Function
    

        Public Overridable Overloads Function getProductionDate() As String
        Return Me.f_productionDate
        End Function
    

        Public Overridable Overloads Function getStartProductionDate() As String
        Return Me.f_startProductionDate
        End Function
    

        Public Overridable Overloads Function getDescription() As String
        Return Me.f_description
        End Function
    

        Public Overridable Overloads Function getKeywords() As String
        Return Me.f_keywords
        End Function
    

        Public Overridable Overloads Function getCategory() As String
        Return Me.f_category
        End Function
    

        Public Overridable Overloads Function [getType]() As String
        Return Me.f_type
        End Function
    

        Public Overridable Overloads Function getSmallImage() As String
        Return Me.f_smallImage
        End Function
    

        Public Overridable Overloads Function getMediumImage() As String
        Return Me.f_mediumImage
        End Function
    

        Public Overridable Overloads Function getLargeImage() As String
        Return Me.f_largeImage
        End Function
    

        Public Overridable Overloads Function getTimeEntered() As String
        Return Me.f_timeEntered
        End Function
    

        Public Overridable Overloads Function getLastModified() As String
        Return Me.f_lastModified
        End Function
    

        Public Overridable Overloads Function getPrice() As Money
        Return Me.f_price
        End Function
    

        Public Overridable Overloads Function getComment() As String
        Return Me.f_comment
        End Function
    

        Public Overridable Overloads Function getCustoms() As String
        Return Me.f_customs
        End Function
    

        Public Overridable Overloads Function getDownloads() As String
        Return Me.f_downloads
        End Function
    

        Public Overridable Overloads Function getGroups() As String
        Return Me.f_groups
        End Function
    

        Public Overridable Overloads Function getOptions() As String
        Return Me.f_options
        End Function
    

        Public Overridable Overloads Function getPermissions() As String
        Return Me.f_permissions
        End Function
    

        Public Overridable Overloads Function getSpecials() As String
        Return Me.f_specials
        End Function
    

        Public Overridable Overloads Sub setDownloadable(ByVal downloadable As Boolean)
        Me.f_downloadable = downloadable
        End Sub
    

        Public Overridable Overloads Function isDownloadable() As Boolean
        Return Me.f_downloadable
        End Function
    

        Public Overridable Overloads Function getEnabled() As String
        Return Me.f_enabled
        End Function
    

        Public Overridable Overloads Function getTotal() As Money
        Dim itemTotal As Money = New Money(Me.f_price)
        itemTotal.multiply(JR.intValue(JR.boxInteger(Me.f_number)))
        Return itemTotal
        End Function
    

        Public Overridable Overloads Function toHashMap() As HashMap
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "toHashMap")
        End If
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        hashMap.put(Me.f_basicItemData.f_ID, Me.f_itemId)
        hashMap.put(Me.f_basicItemData.f_NUMBER, Me.f_number)
        hashMap.put(Me.f_basicItemData.f_INBASKETS, Me.f_inBaskets)
        hashMap.put(Me.f_basicItemData.f_WEIGHT, Me.f_weight)
        hashMap.put(EntryData.getInstance().f_ENABLE, Me.f_enabled)
        hashMap.put(Me.f_basicItemData.f_NEWORUSED, Me.f_newOrUsed)
        hashMap.put(Me.f_basicItemData.f_SUMMARY, Me.f_summary)
        hashMap.put(Me.f_basicItemData.f_DISTRIBUTOR, Me.f_distributor)
        hashMap.put(Me.f_basicItemData.f_IDUSEDBYDISTRIBUTOR, Me.f_idUsedByDistributor)
        hashMap.put(Me.f_basicItemData.f_PRODUCEDBY, Me.f_producedBy)
        hashMap.put(Me.f_basicItemData.f_PRODUCTIONDATE, Me.f_productionDate)
        hashMap.put(Me.f_basicItemData.f_STARTPRODUCTIONDATE, Me.f_startProductionDate)
        hashMap.put(Me.f_basicItemData.f_DESCRIPTION, Me.f_description)
        hashMap.put(Me.f_basicItemData.f_KEYWORDS, Me.f_keywords)
        hashMap.put(Me.f_basicItemData.f_CATEGORY, Me.f_category)
        hashMap.put(Me.f_basicItemData.f_TYPE, Me.f_type)
        hashMap.put(Me.f_basicItemData.f_SMALLIMAGE, Me.f_smallImage)
        hashMap.put(Me.f_basicItemData.f_MEDIUMIMAGE, Me.f_mediumImage)
        hashMap.put(Me.f_basicItemData.f_LARGEIMAGE, Me.f_largeImage)
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JR.toString(JR.boxLong(calendar_.getTimeInMillis()))
        hashMap.put(EntryData.getInstance().f_LASTMODIFIED, time)
        hashMap.put(Me.f_basicItemData.f_PRICE, JR.toString(Me.f_price))
        hashMap.put(Me.f_basicItemData.f_COMMENT, Me.f_comment)
        hashMap.put(Me.f_basicItemData.f_CUSTOMS, Me.f_customs)
        hashMap.put(Me.f_basicItemData.f_DOWNLOADS, Me.getDownloads())
        hashMap.put(Me.f_basicItemData.f_GROUPS, Me.f_groups)
        hashMap.put(Me.f_basicItemData.f_OPTIONS, Me.f_options)
        hashMap.put(Me.f_basicItemData.f_PERMISSIONS, Me.f_permissions)
        hashMap.put(Me.f_basicItemData.f_SPECIALS, Me.f_specials)
        Return hashMap
        End Function
    

        Public Overridable Overloads Function toVector() As BasicArrayList
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "toVector")
        End If
        Dim values As BasicArrayList = New BasicArrayListD()
        values.add(Me.f_itemId)
        values.add(Me.f_number)
        values.add(Me.f_inBaskets)
        values.add(Me.f_weight)
        values.add(Me.f_enabled)
        values.add(Me.f_newOrUsed)
        values.add(Me.f_summary)
        values.add(Me.f_distributor)
        values.add(Me.f_idUsedByDistributor)
        values.add(Me.f_producedBy)
        values.add(Me.f_productionDate)
        values.add(Me.f_startProductionDate)
        values.add(Me.f_description)
        values.add(Me.f_keywords)
        values.add(Me.f_category)
        values.add(Me.f_type)
        values.add(Me.getSmallImage())
        values.add(Me.getMediumImage())
        values.add(Me.getLargeImage())
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JR.toString(JR.boxLong(calendar_.getTimeInMillis()))
        values.add(time)
        values.add(time)
        values.add(JR.toString(Me.f_price))
        values.add(Me.f_comment)
        values.add(Me.f_customs)
        values.add(Me.getDownloads())
        values.add(Me.f_groups)
        values.add(Me.f_options)
        values.add(Me.f_permissions)
        values.add(Me.f_specials)
        Return values
        End Function
    

        Public Overridable Overloads Function getKey() As Object
        Return CObj(Me.getId())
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

