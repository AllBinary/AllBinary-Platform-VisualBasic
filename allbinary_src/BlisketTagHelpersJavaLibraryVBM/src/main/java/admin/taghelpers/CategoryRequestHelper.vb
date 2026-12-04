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

    Public Class CategoryRequestHelper
        Inherits ModifyTable
        Public f_logUtil As LogUtil
        Public f_pageContext As PageContext
        Public f_hashMap As HashMap
        Public f_request As HttpServletRequest
        Public f_categoryLoaderInterface As CategoryLoaderInterface
        Public f_categoryInterface As CategoryInterface
        Public f_childCategoryInterface As CategoryInterface
        Public f_transformInfoInterface As TransformInfoInterface
        Public Shared f_categoryRequest As String

        Shared Sub New()
            CategoryRequestHelper.f_categoryRequest = JR.toString(New StringMaker().append("<").append(CategoryData.getInstance().f_REQUEST).append(">"))
        End Sub

        Private Sub jfields_CategoryRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_CategoryRequestHelper()
        Try
            Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
            Me.f_pageContext = pageContext
            Me.f_hashMap = hashMap
            Me.getXmlData()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "CategoryRequestHelper()", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub getXmlData()
        Try
            Dim map_ As Map = Me.f_request.getParameterMap()
            Dim categoryData_ As CategoryData = CategoryData.getInstance()
            Dim keys As [Set] = map_.keySet()
            Dim keyArray As Object() = keys.toArray()
            Dim size As Integer = keyArray.Length
            If size > 0 Then
                Dim xmlRequest As String = CType(keyArray(0), String)
                Dim index As Integer = 1
                Do While (index < size) AndAlso (Not (JString.startsWith(xmlRequest, CategoryRequestHelper.f_categoryRequest)))
                    xmlRequest = CType(keyArray(index), String)
                    If JString.startsWith(xmlRequest, CategoryRequestHelper.f_categoryRequest) Then
                    GoTo jbreak1
                    End If
                jcontinue1:
                Loop
                jbreak1:
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                    Me.f_logUtil.putF(xmlRequest, Me, "getXmlData()")
                End If
                Dim document_ As Document = DomDocumentHelper.create(xmlRequest)
                Dim requestNode As Node = DomSearchHelper.getNode(categoryData_.f_REQUEST, document_.getChildNodes())
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                    Me.f_logUtil.putF(XmlDocumentHelper.toString(document_), Me, "getXmlData()")
                End If
                Me.setCategoryLoader(requestNode)
                Dim parentCategoryNode As Node = DomSearchHelper.getNode(categoryData_.f_PARENT, requestNode.getChildNodes())
                Dim categoryNode As Node = DomSearchHelper.getNode(categoryData_.f_NAME, parentCategoryNode.getChildNodes())
                Me.f_categoryInterface = CType(New StoreCategoryFactory(Me.f_transformInfoInterface).getRootInstanceFromNode(categoryNode), CategoryInterface)
                Me.f_categoryInterface = Me.f_categoryLoaderInterface.[get](Me.f_categoryInterface)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                    Me.f_categoryInterface.log()
                    Me.f_logUtil.putF("Loaded Parent Category", Me, "getXmlData()")
                End If
                Dim childCategoryNode As Node = DomSearchHelper.getNodeNoThrow(categoryData_.f_NAME, requestNode.getChildNodes())
                If childCategoryNode IsNot Nothing Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                        Me.f_logUtil.putF("Loading Child Category", Me, "getXmlData()")
                    End If
                    Me.f_childCategoryInterface = CType(New StoreCategoryFactory(Me.f_transformInfoInterface).getInstance(childCategoryNode), CategoryInterface)
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                        Me.f_childCategoryInterface.log()
                        Me.f_logUtil.putF("Loaded Child Category", Me, "getXmlData()")
                    End If
                Else
                    Me.f_childCategoryInterface = Me.f_categoryInterface
                End If
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getXmlData()", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub setCategoryLoader(ByVal requestNode As Node)
        Dim storeNameNode As Node = DomSearchHelper.getNode(StoreFrontData.getInstance().f_NAME, requestNode.getChildNodes())
        If storeNameNode IsNot Nothing Then
            Dim storeName As String = DomNodeHelper.getTextNodeValue(storeNameNode)
            If storeName IsNot Nothing Then
                Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(storeName)
                Me.f_transformInfoInterface = CType(New TransformInfoBasic(storeFrontInterface_, Me.f_hashMap, Me.f_pageContext), TransformInfoInterface)
                If Me.f_transformInfoInterface Is Nothing Then
                    Throw JR.toThrow(New JException("TransformInfo null"))
                End If
                Dim storeCategoryFactory_ As StoreCategoryFactory = New StoreCategoryFactory(Me.f_transformInfoInterface)
                Me.f_categoryLoaderInterface = CategoryLoaderFactory.getInstance(storeCategoryFactory_)
            Else
                Throw JR.toThrow(New JException("Store Name Error: " & JR.str(storeName)))
            End If
        End If
        End Sub
    

        Public Overloads Overrides Function insert() As String
        Try
            Dim success As String = "Successfully Added the following to the Category table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("inserting", Me, "insert()")
            End If
            Me.f_categoryLoaderInterface.insert(Me.f_categoryInterface, Me.f_childCategoryInterface)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "insert()")
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to add item to Category"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "insert()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function delete() As String
        Try
            Dim success As String = "Successfully Removed " & JR.str(CategoryData.getInstance().f_NAME) & "=" & JR.str(Me.f_childCategoryInterface.getPath())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("Deleting", Me, "delete()")
            End If
            Me.f_categoryLoaderInterface.delete(Me.f_categoryInterface, Me.f_childCategoryInterface)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "delete()")
            End If
            Return success
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Try
                Dim [error] As String = "Failed to remove category: " & JR.str(Me.f_childCategoryInterface.getPath())
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                    Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "delete()", e)
                End If
                Return [error]
            Catch jex4 As System.Exception
                Dim jt4 As Object = JR.throwable(jex4)
                If TypeOf jt4 Is JException Then
                    Dim e2 As JException = jt4
                Dim [error] As String = "Failed to remove category and show the path of the failed category"
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                    Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "delete()", e2)
                End If
                Return [error]
                Else
                    Throw
                End If
            End Try
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function viewCategory() As String
        Try
            Dim document_ As Document = New CategoryComponent(Me.f_childCategoryInterface).toXmlDoc()
            Dim xmlString As String = XmlDocumentHelper.toString(document_)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(xmlString, Me, "viewCategory()")
            End If
            Return xmlString
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Dim [error] As String = "Failed to get Category"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "viewCategory()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function viewCategories() As String
        Try
            Dim success As String = StringUtil.getInstance().f_EMPTY_STRING
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "viewCategories()")
            End If
            Return success
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Dim [error] As String = "Failed to view Categories table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "viewCategories()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function update() As String
        Try
            Dim success As String = "New Item Successfully added"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "update()")
            End If
            Return success
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Dim [error] As String = "Failed to add Item"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "update()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

