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

    Public Class ProductListing
        Implements ProductListingInterface
        Public f_logUtil As LogUtil
        Public f_directory As Directory
        Public f_basicItemData As BasicItemData
        Public f_storeFronts As StoreFrontsEntity
        Public f_staticPages As StaticPagesEntity
        Public f_inventory_u0 As InventoryEntity
        Public f_searchRequest As SearchRequest
        Public f_INVENTORY_u9 As String

        Private Sub jfields_ProductListing()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_directory = Directory.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
            Me.f_INVENTORY_u9 = ".InventoryView"
        End Sub
    

        Public Sub New(ByVal searchRequest As SearchRequest)
            Me.jfields_ProductListing()
        Me.f_searchRequest = searchRequest
        Me.f_storeFronts = New StoreFrontsEntity()
        Me.f_staticPages = New StaticPagesEntity()
        Me.f_inventory_u0 = New InventoryEntity()
        End Sub
    

        Public Overloads Function getHashSet(ByVal storeFront As StoreFrontInterface) As HashSet
        Dim inventoryColumnUtil As InventoryColumnUtil = InventoryColumnUtil.getInstance()
        Dim keywords As BasicArrayList = inventoryColumnUtil.getColumnWhereLike(Me.f_inventory_u0, storeFront.getCategoryPath(), Me.f_basicItemData.f_KEYWORDS)
        Dim subStoreVector As BasicArrayList = storeFront.getSubStores()
        Dim size As Integer = subStoreVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim subStore As String = CType(subStoreVector.[get](index), String)
            Dim substoreKeywords As BasicArrayList = inventoryColumnUtil.getColumnWhereLike(Me.f_inventory_u0, JR.str(AbPathData.getInstance().f_SEPARATOR) & JR.str(subStore), Me.f_basicItemData.f_CATEGORY)
            keywords.addAllList(substoreKeywords)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim uniqueTokens As UniqueTokens = New UniqueTokens()
        Dim keywordHashSet As HashSet = uniqueTokens.getWhithoutDashesAndSkipNumberOnlyTokens(keywords)
        Return keywordHashSet
        End Function
    

        Public Overloads Sub savePage(ByVal file As String, ByVal data As String)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_STATICPAGEGENERATIONLOGGING) Then
            Me.f_logUtil.putF("Creating File: " & JR.str(file), Me, "generateAll()")
        End If
        Dim newFile As AbFile = AbFile.createAbFile(file)
        If newFile.exists() Then
            newFile.delete()
        End If
        newFile.createNewFile()
        If newFile.exists() Then
            Dim idOutData As AbDataOutputStream = DataOutputStreamFactory.getInstance().getInstanceForAbFile(newFile)
            idOutData.writeBytes(data)
            idOutData.flush()
            StreamUtil.getInstance().close(idOutData)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_STATICPAGEGENERATIONLOGGING) Then
                Me.f_logUtil.putF("Wrote Total Bytes: " & JR.str(newFile.length()), Me, "generateAll()")
            End If
        Else
            Throw JR.toThrow(New JException("Could Not Create: " & JR.str(file)))
        End If
        End Sub
    

        Public Overloads Sub create(ByVal keywordData As String, ByVal keywordFilenameHashMap As HashMap, ByVal vector As BasicArrayList, ByVal staticPath As AbPath)
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim hashMap As HashMap = SpecialCharacterUtil.getHashMap()
        hashMap.put(CommonSeps.getInstance().f_SPACE, StringUtil.getInstance().f_EMPTY_STRING)
        Dim pageName As String = New Replace(hashMap).all(keywordData)
        Dim searchParams As SearchParams = Me.f_searchRequest.getParams()
        searchParams.add(Me.f_basicItemData.f_KEYWORDS, keywordData)
        searchParams.setStartPage(CommonPhoneStrings.getInstance().f_ZERO)
        Me.f_searchRequest.setParams(searchParams)
        Me.f_searchRequest.setFileBaseName(pageName)
        Dim abeClientInformation As AbeClientInformationInterface = ServiceClientInformationInterfaceFactory.getInstance()
        Dim inventorySearchUtil As InventorySearchUtil = InventorySearchUtil.getInstance()
        Dim productListingPages As String() = inventorySearchUtil.search(abeClientInformation, Me.f_searchRequest, vector)
        If True Then
        Dim index As Integer = 0
        Do While index < productListingPages.Length
            If productListingPages(index) Is Nothing Then
                GoTo jbreak2
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_STATICPAGEGENERATIONLOGGING) Then
                Me.f_logUtil.putF("Saving Listing: " & JR.str(index), Me, "generateAll()")
            End If
            Dim indexStr As String = StringUtil.getInstance().f_EMPTY_STRING
            If index > 0 Then
                indexStr = JR.toString(JR.boxInteger(index))
            End If
            keywordFilenameHashMap.put(keywordData, JR.str(pageName) & JR.str(indexStr))
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(JR.toString(staticPath))
            stringBuffer.append(pageName)
            stringBuffer.append(indexStr)
            stringBuffer.append(AbPathData.getInstance().f_EXTENSION_SEP)
            stringBuffer.append(InputOutputTypeData.getInstance().f_DEFAULT)
            Dim file As String = JR.toString(stringBuffer)
            If Not (Me.f_directory.create(staticPath)) Then
                Throw JR.toThrow(New JException("Could Not Create Directory: " & JR.str(staticPath)))
            End If
            Me.savePage(file, productListingPages(index))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Sub addStaticPageInfoToDatabase(ByVal storeFront As StoreFrontInterface, ByVal keywordFilenameHashMap As HashMap)
        Dim keywordHashSet As [Set] = keywordFilenameHashMap.keySet()
        Dim keywordArray As Object() = keywordHashSet.toArray()
        Dim size As Integer = keywordArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim insertVector As BasicArrayList = New BasicArrayListD()
            Dim keywordData As String = CType(keywordArray(index), String)
            Dim fileName As String = CType(keywordFilenameHashMap.[get](keywordData), String)
            insertVector.add(storeFront.getName())
            insertVector.add(keywordData)
            insertVector.add(fileName)
            Me.f_staticPages.insert(insertVector)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        End Sub
    

        Public Overridable Overloads Function generateAll() As String
        Try
            Dim storeFront As StoreFrontInterface = Me.f_searchRequest.getStoreFront()
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(URLGLOBALS.getWebappPath())
            stringBuffer.append(storeFront.getName())
            stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
            stringBuffer.append(storeFront.getStaticPath())
            Dim staticPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_STATICPAGEGENERATIONLOGGING) Then
                Me.f_logUtil.putF("Store Static Pages Path: " & JR.str(staticPath), Me, "generateAll()")
            End If
            Dim keywordHashSet As HashSet = Me.getHashSet(storeFront)
            Dim keywordArray As Object() = keywordHashSet.toArray()
            Dim size As Integer = keywordArray.Length
            Dim keywordFilenameHashMap As HashMap = StdUtil.getInstance().createHashMap()
            If size = 0 Then
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append("Products For ")
                stringBuffer.append(storeFront.getName())
                stringBuffer.append(" Store Not Found")
                Return JR.toString(stringBuffer)
            End If
            Dim inventorySearchUtil As InventorySearchUtil = InventorySearchUtil.getInstance()
            Dim vector As BasicArrayList = inventorySearchUtil.getBasicItemIdColumn(Me.f_searchRequest)
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim keywordData As String = CType(keywordArray(index), String)
                If JString.length(keywordData) > 1 Then
                    Me.create(keywordData, keywordFilenameHashMap, vector, staticPath)
                End If
            jcontinue4:
                index += 1
            Loop
            End If
            jbreak4:
            Me.addStaticPageInfoToDatabase(storeFront, keywordFilenameHashMap)
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append("Static Files Generated Successfully For ")
            stringBuffer.append(storeFront.getName())
            stringBuffer.append(" it used packages ")
            stringBuffer.append(storeFront.getPackageLocation())
            stringBuffer.append(Me.f_INVENTORY_u9)
            Return JR.toString(stringBuffer)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function generateAll(ByVal storeName As String) As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            If storeName IsNot Nothing Then
                If JString.compareTo(storeName, GLOBALS2.f_GENERATEALLSTORES) <> 0 Then
                    Me.f_searchRequest.setStoreFront(Me.f_storeFronts.getStoreFrontInterface(storeName))
                    stringBuffer.append(Me.generateAll())
                    stringBuffer.append("<br />")
                Else
                    Dim storeFrontVector As BasicArrayList = Me.f_storeFronts.getStoreFrontNames()
                    Dim size As Integer = storeFrontVector.size()
                    If True Then
                    Dim index As Integer = 0
                    Do While index < size
                        storeName = CType(storeFrontVector.[get](index), String)
                        Me.f_searchRequest.setStoreFront(Me.f_storeFronts.getStoreFrontInterface(storeName))
                        stringBuffer.append(Me.generateAll())
                        stringBuffer.append("<br />")
                    jcontinue5:
                        index += 1
                    Loop
                    End If
                    jbreak5:
                End If
            Else
                Return "Generation Failed No Store Specified<br/>"
            End If
            stringBuffer.append("All Static Pages Generated<br/>")
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_ProductListingInterface_generateAll_1() As String Implements ProductListingInterface.generateAll
            Return Me.generateAll()
        End Function

        Private Function jimpl_ProductListingInterface_generateAll_2(ByVal jp0 As String) As String Implements ProductListingInterface.generateAll
            Return Me.generateAll(jp0)
        End Function
    End Class

End Namespace

