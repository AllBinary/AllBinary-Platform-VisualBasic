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

    Public Class InventorySearch
        Implements InventoryViewSearchInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_basicItemData As BasicItemData
        Public f_searchRequest As SearchRequest

        Private Sub jfields_InventorySearch()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal searchRequest_ As SearchRequest)
            MyBase.New()
            Me.jfields_InventorySearch()
        
        Me.f_searchRequest = searchRequest_
        End Sub
    

        Public Overridable Overloads Function searchSingleStaticPage() As String
        Try
            Dim storeFront As StoreFrontInterface = Me.f_searchRequest.getStoreFront()
            Dim searchParams_ As SearchParams = Me.f_searchRequest.getParams()
            Dim columnValueHashMap As HashMap = searchParams_.[get]()
            Dim file As String = New StaticPagesEntity().getFile(storeFront.getName(), New Replace("-", CommonSeps.getInstance().f_SPACE).all(CType(columnValueHashMap.[get](Me.f_basicItemData.f_KEYWORDS), String)))
            If StringValidationUtil.getInstance().isEmpty(file) Then
                Return Nothing
            Else
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append(storeFront.getCurrentHostName())
                stringBuffer.append(storeFront.getCurrentHostNamePath())
                stringBuffer.append(storeFront.getStaticPath())
                stringBuffer.append(file)
                stringBuffer.append(Me.f_searchRequest.getParams().getEndPage())
                stringBuffer.append(AbPathData.getInstance().f_EXTENSION_SEP)
                stringBuffer.append(InputOutputTypeData.getInstance().f_DEFAULT)
                Dim filePath As String = New Replace(CommonSeps.getInstance().f_SPACE, "%20").all(JR.toString(stringBuffer))
                Return filePath
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "searchSingleStaticPage", e)
            End If
            Throw JR.toThrow(New JException("Failed retrieve Single Product Page Static"))
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function searchSingleDynamicPage() As String
        Try
            Dim str As String() = Me.search()
            Return str(Me.f_searchRequest.getParams().getStartPageInt().intValue())
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_PRODUCTSEARCHLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "searchSingleDynamicPage", e)
            End If
            Throw JR.toThrow(New JException("Failed retrieve Single Product Page Dynamically"))
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function search() As String()
        Dim abeClientInformation_ As AbeClientInformationInterface = ServiceClientInformationInterfaceFactory.getInstance()
        Dim inventorySearchUtil_ As InventorySearchUtil = InventorySearchUtil.getInstance()
        Dim vector As BasicArrayList = inventorySearchUtil_.getBasicItemIdColumn(Me.f_searchRequest)
        Return inventorySearchUtil_.search(abeClientInformation_, Me.f_searchRequest, vector)
        End Function
    

        Public Overridable Overloads Function getProduct(ByVal product As String) As String
        Dim abeClientInformation_ As AbeClientInformationInterface = ServiceClientInformationInterfaceFactory.getInstance()
        Return InventorySearchProductUtil.getInstance().getProduct(abeClientInformation_, Me.f_searchRequest, product)
        End Function

        Private Function jimpl_InventoryViewSearchInterface_searchSingleStaticPage_1() As String Implements InventoryViewSearchInterface.searchSingleStaticPage
            Return Me.searchSingleStaticPage()
        End Function

        Private Function jimpl_InventoryViewSearchInterface_searchSingleDynamicPage_2() As String Implements InventoryViewSearchInterface.searchSingleDynamicPage
            Return Me.searchSingleDynamicPage()
        End Function

        Private Function jimpl_InventoryViewSearchInterface_search_3() As String() Implements InventoryViewSearchInterface.search
            Return Me.search()
        End Function

        Private Function jimpl_InventoryViewSearchInterface_getProduct_4(ByVal jp0 As String) As String Implements InventoryViewSearchInterface.getProduct
            Return Me.getProduct(jp0)
        End Function
    End Class

End Namespace

