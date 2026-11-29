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

    Public Class CategoryLoader
        Inherits CategoryModifierTree
        Implements CategoryLoaderInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_CategoryLoader()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal categoryFactoryInterface As CategoryFactoryInterface)
            MyBase.New(categoryFactoryInterface)
            Me.jfields_CategoryLoader()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "CategoryLoader(CategoryFactoryInterface categoryFactoryInterface)")
        End If
        End Sub
    

        Public Overridable Overloads Function getDoc(ByVal categoryInterface As CategoryInterface) As Document
        Try
            If categoryInterface.getProperties().getPath(categoryInterface.getHierarchy()) IsNot Nothing Then
                If categoryInterface.getHierarchy().getLevel() = 1 Then
                    Dim rootAbFile As AbFile = AbFile.createAbFileFromAbPath(categoryInterface.getRootFilePath())
                    If Not (rootAbFile.isDirectory()) Then
                        rootAbFile.mkdirs()
                        If Not (rootAbFile.isDirectory()) Then
                            Throw JR.toThrow(New JException("Could Not Create Directory"))
                        End If
                        Me.save(categoryInterface)
                    End If
                End If
                Dim fileAbPath As AbPath = categoryInterface.getFilePath()
                Dim cryptFileReader As CryptFileReader = New CryptFileReader(CategoryData.getInstance().f_UNCRYPTED_EXTENSION, CategoryData.getInstance().f_ENCRYPTED_EXTENSION)
                Dim document As Document = DomDocumentHelper.create(cryptFileReader.[get](fileAbPath))
                Return document
            Else
                Throw JR.toThrow(New JException("Null Category"))
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Try
                    categoryInterface.log()
                Catch jex2 As System.Exception
                    Dim jt2 As Object = JR.throwable(jex2)
                    If TypeOf jt2 Is JException Then
                        Dim e2 As JException = jt2
                    Me.f_logUtil.put("Could Not Log Category", Me, "getDoc", e)
                    Else
                        Throw
                    End If
                End Try
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "getDoc", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function [get](ByVal categoryInterface As CategoryInterface) As CategoryInterface
        Try
            Dim document As Document = Me.getDoc(categoryInterface)
            Dim categoryNode As Node = DomSearchHelper.getNode(CategoryData.getInstance().f_NAME, document.getChildNodes())
            Return Me.addProperties(categoryInterface, categoryNode.getChildNodes())
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_GET, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function [get](ByVal document As Document) As CategoryInterface
        Try
            Dim categoryNode As Node = DomSearchHelper.getNode(CategoryData.getInstance().f_NAME, document.getChildNodes())
            Dim loadedCategoryInterface As CategoryInterface = Me.f_categoryFactoryInterface.getRootInstanceFromNode(categoryNode)
            Return Me.addProperties(loadedCategoryInterface, categoryNode.getChildNodes())
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_GET, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getAll(ByVal categoryInterface As CategoryInterface) As CategoryInterface
        Try
            Dim document As Document = Me.getDoc(categoryInterface)
            Return Me.getAll(document)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_GET, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function getAll(ByVal document As Document) As CategoryInterface
        Try
            Dim categoryNode As Node = DomSearchHelper.getNode(CategoryData.getInstance().f_NAME, document.getChildNodes())
            Dim loadedCategoryInterface As CategoryInterface = Me.f_categoryFactoryInterface.getRootInstanceFromNode(categoryNode)
            Return Me.addProperties(loadedCategoryInterface, categoryNode.getChildNodes())
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_GET, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function getAll(ByVal parentCategoryInterface As CategoryInterface, ByVal categoryNodeList As NodeList) As CategoryInterface
        Try
            If categoryNodeList IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < categoryNodeList.getLength()
                    Dim categoryNode As Node = categoryNodeList.item(index)
                    If (categoryNode IsNot Nothing) AndAlso (categoryNode.getNodeName().compareTo(CategoryData.getInstance().f_NAME) = 0) Then
                        Dim categoryInterface As CategoryInterface = CType(Me.f_categoryFactoryInterface.getInstance(parentCategoryInterface.getHierarchy().getRoot(), parentCategoryInterface, categoryNode), CategoryInterface)
                        parentCategoryInterface.addChild(categoryInterface)
                    End If
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
            End If
            Return parentCategoryInterface
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_GET, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function addProperties(ByVal loadedCategoryInterface As CategoryInterface, ByVal categoryNodeList As NodeList) As CategoryInterface
        Try
            If categoryNodeList IsNot Nothing Then
                If True Then
                Dim index As Integer = 0
                Do While index < categoryNodeList.getLength()
                    Dim categoryNode As Node = categoryNodeList.item(index)
                    If (categoryNode IsNot Nothing) AndAlso (categoryNode.getNodeName().compareTo(CategoryData.getInstance().f_NAME) = 0) Then
                        Dim categoryPropertiesInterface As CategoryPropertiesInterface = CType(New CategoryProperties(categoryNode), CategoryPropertiesInterface)
                        loadedCategoryInterface.addChildProperty(categoryPropertiesInterface)
                    End If
                jcontinue2:
                    index += 1
                Loop
                End If
                jbreak2:
            End If
            Return loadedCategoryInterface
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLLOGGING) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, Me.f_commonStrings.f_GET, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_CategoryLoaderInterface_getDoc_1(ByVal jp0 As CategoryInterface) As Document Implements CategoryLoaderInterface.getDoc
            Return Me.getDoc(jp0)
        End Function

        Private Function jimpl_CategoryLoaderInterface_get_2(ByVal jp0 As CategoryInterface) As CategoryInterface Implements CategoryLoaderInterface.[get]
            Return Me.[get](jp0)
        End Function

        Private Function jimpl_CategoryLoaderInterface_getAll_3(ByVal jp0 As CategoryInterface) As CategoryInterface Implements CategoryLoaderInterface.getAll
            Return Me.getAll(jp0)
        End Function

        Private Sub jimpl_CategoryModifierTreeInterface_insert_1(ByVal jp0 As CategoryInterface, ByVal jp1 As CategoryInterface) Implements CategoryModifierTreeInterface.insert
            Me.insert(jp0, jp1)
        End Sub

        Private Sub jimpl_CategoryModifierTreeInterface_delete_2(ByVal jp0 As CategoryInterface, ByVal jp1 As CategoryInterface) Implements CategoryModifierTreeInterface.delete
            Me.delete(jp0, jp1)
        End Sub
    End Class

End Namespace

