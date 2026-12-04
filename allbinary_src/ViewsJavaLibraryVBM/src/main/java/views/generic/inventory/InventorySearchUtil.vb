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

    Public Class InventorySearchUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_commonPhoneStrings As CommonPhoneStrings
        Public f_basicItemData As BasicItemData
        Public Shared f_instance As InventorySearchUtil

        Shared Sub New()
            InventorySearchUtil.f_instance = New InventorySearchUtil()
        End Sub

        Public Sub New()
            Me.jfields_InventorySearchUtil()
        End Sub

        Private Sub jfields_InventorySearchUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_commonPhoneStrings = CommonPhoneStrings.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As InventorySearchUtil
        Return InventorySearchUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getBasicItemIdColumn(ByVal searchRequest_ As SearchRequest) As BasicArrayList
        Dim inventoryEntityInterface_ As InventoryEntity = InventoryEntityFactory.getInstance().getInventoryEntityInstance()
        Dim storeFrontInterface_ As StoreFrontInterface = searchRequest_.getStoreFront()
        Dim inventorySearchUtil_ As InventoryColumnUtil = InventoryColumnUtil.getInstance()
        Dim column As BasicArrayList = inventorySearchUtil_.getColumnWhereLike(inventoryEntityInterface_, storeFrontInterface_.getCategoryPath(), Me.f_basicItemData.f_ID)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGING) Then
            Me.f_logUtil.putF("Number Of Items Found: " & JR.str(column.size()), Me, "search")
        End If
        Dim subStoreVector As BasicArrayList = storeFrontInterface_.getSubStores()
        Dim size As Integer = subStoreVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim subStore As String = CType(subStoreVector.[get](index), String)
            Dim substoreIdColumn As BasicArrayList = inventorySearchUtil_.getColumnWhereLike(inventoryEntityInterface_, subStore, Me.f_basicItemData.f_ID)
            column.addAllList(substoreIdColumn)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGING) Then
            Me.f_logUtil.putF("Number Of Items Found Including SubStores: " & JR.str(column.size()), Me, "search")
        End If
        Return column
        End Function
    

        Public Overloads Function getNoResults(ByVal viewDocumentInterface As TransformDocumentInterface, ByVal inventoryNode As Node) As String
        inventoryNode.appendChild(ModDomHelper.createNameValueNodes(viewDocumentInterface.getDoc(), SearchData.f_TOTAL_NUMBER_PAGES, Me.f_commonPhoneStrings.f_ZERO))
        inventoryNode.appendChild(ModDomHelper.createNameValueNodes(viewDocumentInterface.getDoc(), SearchData.f_TOTAL_NUMBER_ITEMS, Me.f_commonPhoneStrings.f_ZERO))
        Dim success As String = XmlDocumentHelper.toString(viewDocumentInterface.getDoc())
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGING) Then
            Me.f_logUtil.putF("No Results Xml: " & JR.str(success), Me, "search")
        End If
        Return success
        End Function
    

        Public Overridable Overloads Function search(ByVal abeClientInformation As AbeClientInformationInterface, ByVal searchRequest_ As SearchRequest, ByVal column As BasicArrayList) As String()
        Try
            Dim inventoryEntityInterface_ As InventoryEntity = InventoryEntityFactory.getInstance().getInventoryEntityInstance()
            Dim searchParams_ As SearchParams = searchRequest_.getParams()
            Dim startPage As Integer = searchParams_.getStartPageInt().intValue()
            Dim endPage As Integer = searchParams_.getEndPageInt().intValue()
            Dim pageLength As Integer = searchParams_.getLengthInt().intValue()
            Dim savedPagesInRange As Integer = 0
            Dim columnValueHashMap As HashMap = searchParams_.[get]()
            Dim keyword As String = New Replace("-", CommonSeps.getInstance().f_SPACE).all(CType(columnValueHashMap.[get](Me.f_basicItemData.f_KEYWORDS), String))
            If StringValidationUtil.getInstance().isEmpty(keyword) Then
                Return Nothing
            End If
            Dim stringBuffer As StringMaker = New StringMaker()
            If startPage >= 0 Then
                If pageLength = 0 Then
                    pageLength = SearchData.f_DEFAULT_PAGE_LENGTH
                End If
                Dim MAXPAGES As Integer = 100
                Dim productListingPages As String() = New String((MAXPAGES) - 1) {}
                Dim documents As Document() = New Document((MAXPAGES) - 1) {}
                Dim inventoryNodes As Node() = New Node((MAXPAGES) - 1) {}
                keyword = JString.toUpperCase(keyword)
                Dim lastPage As Integer = -1
                Dim numberOfResultsOnCurrentPage As Integer = 0
                Dim numberOfResults As Integer = 0
                Dim viewDocumentInterface As TransformDocumentInterface = TransformStoreDocumentFactory.getInstance(searchRequest_)
                Dim inventoryNode As Node = viewDocumentInterface.getDoc().createElement(InventoryData.f_INVENTORY)
                viewDocumentInterface.getBaseNode().appendChild(inventoryNode)
                inventoryNode.appendChild(ModDomHelper.createNameValueNodes(viewDocumentInterface.getDoc(), SearchData.f_PAGE, JR.toString(JR.boxInteger(startPage))))
                If searchRequest_.getFileBaseName() IsNot Nothing Then
                    inventoryNode.appendChild(searchRequest_.getFileBaseNameNode(viewDocumentInterface.getDoc()))
                End If
                Dim currentPage As Integer = -1
                Dim size As Integer = column.size()
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim product As String = JString.newString(CType(column.[get](index), String))
                    Dim itemInterface_ As ItemInterface = inventoryEntityInterface_.getItem(product)
                    Dim keywords As String = itemInterface_.getKeywords()
                    keywords = JString.toUpperCase(keywords)
                    If JString.indexOf(keywords, keyword) <> (-1) Then
                        If ((currentPage + 1) >= startPage) AndAlso ((currentPage + 1) <= endPage) Then
                            Dim itemNode As Node = New BasicItemView(itemInterface_, New BasicArrayListD()).toXmlNode(viewDocumentInterface.getDoc())
                            itemNode.appendChild(ModDomHelper.createNameValueNodes(viewDocumentInterface.getDoc(), BasketData.f_ITEMTOTALINBASKET, Me.f_commonPhoneStrings.f_ONE))
                            inventoryNode.appendChild(itemNode.cloneNode(True))
                        End If
                        currentPage = ((numberOfResults + 1) \ pageLength) - 1
                        numberOfResultsOnCurrentPage += 1
                        If lastPage < currentPage Then
                            If (currentPage >= startPage) AndAlso (currentPage <= endPage) Then
                                inventoryNode.appendChild(ModDomHelper.createNameValueNodes(viewDocumentInterface.getDoc(), SearchData.f_TOTAL_NUMBER_ITEMS_ON_THIS_PAGE, JR.toString(JR.boxInteger(numberOfResultsOnCurrentPage))))
                                documents(currentPage) = viewDocumentInterface.getDoc()
                                inventoryNodes(currentPage) = inventoryNode
                                savedPagesInRange += 1
                                viewDocumentInterface = TransformStoreDocumentFactory.getInstance(searchRequest_)
                                inventoryNode = viewDocumentInterface.getDoc().createElement(InventoryData.f_INVENTORY)
                                viewDocumentInterface.getBaseNode().appendChild(inventoryNode)
                                inventoryNode.appendChild(ModDomHelper.createNameValueNodes(viewDocumentInterface.getDoc(), SearchData.f_PAGE, JR.toString(JR.boxInteger(currentPage + 1))))
                                If searchRequest_.getFileBaseName() IsNot Nothing Then
                                    inventoryNode.appendChild(searchRequest_.getFileBaseNameNode(viewDocumentInterface.getDoc()))
                                End If
                            End If
                            lastPage = currentPage
                            numberOfResultsOnCurrentPage = 0
                        End If
                        numberOfResults += 1
                        If lastPage >= (MAXPAGES - 1) Then
                            GoTo jbreak2
                        End If
                    End If
                jcontinue2:
                    index += 1
                Loop
                End If
                jbreak2:
                If (numberOfResultsOnCurrentPage > 0) AndAlso (((currentPage + 1) >= startPage) AndAlso ((currentPage + 1) <= endPage)) Then
                    inventoryNode.appendChild(ModDomHelper.createNameValueNodes(viewDocumentInterface.getDoc(), SearchData.f_TOTAL_NUMBER_ITEMS_ON_THIS_PAGE, JR.toString(JR.boxInteger(numberOfResultsOnCurrentPage - 1))))
                    documents(lastPage + 1) = viewDocumentInterface.getDoc()
                    inventoryNodes(lastPage + 1) = inventoryNode
                    savedPagesInRange += 1
                End If
                If numberOfResultsOnCurrentPage > 0 Then
                    lastPage += 1
                End If
                If endPage > (MAXPAGES - 1) Then
                    endPage = MAXPAGES - 1
                End If
                If True Then
                Dim index As Integer = startPage
                Do While index <= endPage
                    If index <= lastPage Then
                        Dim tempDocument As Document = documents(index)
                        inventoryNodes(index).appendChild(ModDomHelper.createNameValueNodes(tempDocument, SearchData.f_TOTAL_NUMBER_PAGES, JR.toString(JR.boxInteger(lastPage + 1))))
                        inventoryNodes(index).appendChild(ModDomHelper.createNameValueNodes(tempDocument, SearchData.f_TOTAL_NUMBER_ITEMS, JR.toString(JR.boxInteger(numberOfResults))))
                        If True Then
                        Dim pageIndex As Integer = 0
                        Do While pageIndex <= lastPage
                            stringBuffer.delete(0, stringBuffer.length())
                            stringBuffer.append(searchRequest_.getFileBaseName())
                            If stringBuffer.length() > 0 Then
                                If pageIndex <> 0 Then
                                    stringBuffer.append(JInteger.toString(pageIndex))
                                End If
                                inventoryNodes(index).appendChild(ModDomHelper.createNameValueNodes(tempDocument, SearchData.f_PAGE_INFO, JInteger.toString(pageIndex), JR.toString(stringBuffer)))
                            Else
                                inventoryNodes(index).appendChild(ModDomHelper.createNameValueNodes(tempDocument, SearchData.f_PAGE_INFO, JInteger.toString(pageIndex), SearchData.f_SEARCH))
                            End If
                        jcontinue4:
                            pageIndex += 1
                        Loop
                        End If
                        jbreak4:
                        Dim success As String = XmlDocumentHelper.toString(tempDocument)
                        productListingPages(index) = New StoreTransformer(abeClientInformation, CType(New TransformInfoHttpSearch(searchRequest_), TransformInfoInterface)).translate(success)
                    End If
                jcontinue3:
                    index += 1
                Loop
                End If
                jbreak3:
                If savedPagesInRange = 0 Then
                    Dim result As String = Me.getNoResults(viewDocumentInterface, inventoryNode)
                    productListingPages(0) = New StoreTransformer(abeClientInformation, New TransformInfoHttpSearch(searchRequest_)).translate(result)
                End If
                Return productListingPages
            Else
                Return Nothing
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "search", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

