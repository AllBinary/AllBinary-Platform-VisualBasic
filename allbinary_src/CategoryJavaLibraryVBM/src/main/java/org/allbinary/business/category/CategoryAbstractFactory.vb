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

    Public Class CategoryAbstractFactory
        Implements CategoryFactoryInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings

        Private Sub jfields_CategoryAbstractFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_CategoryAbstractFactory()
        End Sub
    

        Public Overridable Overloads Function getRootInstance() As CategoryInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getRootInstance(ByVal categoryAbPath As AbPath) As CategoryInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getRootInstanceFromNode(ByVal node_ As Node) As CategoryInterface
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal categoryName As String) As CategoryInterface
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getInstance(String)")
            End If
            Dim categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface = CType(New CategoryPropertiesFactory(categoryName), CategoryPropertiesFactoryInterface)
            Return CType(New Category(categoryPropertiesFactoryInterface_), CategoryInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_ENTITYFACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getInstance(String, int)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal categoryName As String) As CategoryInterface
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getInstance(CategoryInterface, CategoryInterface, String)")
            End If
            Dim categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface = CType(New CategoryPropertiesFactory(categoryName), CategoryPropertiesFactoryInterface)
            Return CType(New Category(rootCategoryInterface, parentCategoryInterface, categoryPropertiesFactoryInterface_), CategoryInterface)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_ENTITYFACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getInstance(CategoryInterface, CategoryInterface , String, int)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal node_ As Node) As CategoryInterface
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getInstance(Node)")
            End If
            Dim categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface = CType(New CategoryPropertiesFactory(node_), CategoryPropertiesFactoryInterface)
            Return CType(New Category(categoryPropertiesFactoryInterface_), CategoryInterface)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_ENTITYFACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getInstance(Node, int)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal node_ As Node) As CategoryInterface
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getInstance(CategoryInterface, CategoryInterface, Node)")
            End If
            Dim categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface = CType(New CategoryPropertiesFactory(node_), CategoryPropertiesFactoryInterface)
            Return CType(New Category(rootCategoryInterface, parentCategoryInterface, categoryPropertiesFactoryInterface_), CategoryInterface)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_ENTITYFACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getInstance(CategoryInterface, CategoryInterface, Node, int)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal rootCategoryInterface As CategoryInterface, ByVal parentCategoryInterface As CategoryInterface, ByVal categoryPropertiesHashMap As HashMap) As CategoryInterface
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getInstance(CategoryInterface, CategoryInterface, HashMap)")
            End If
            Dim categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface = CType(New CategoryPropertiesFactory(categoryPropertiesHashMap), CategoryPropertiesFactoryInterface)
            Return CType(New Category(rootCategoryInterface, parentCategoryInterface, categoryPropertiesFactoryInterface_), CategoryInterface)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getInstance(CategoryInterface, CategoryInterface, HashMap)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_CategoryFactoryInterface_getRootInstance_1() As CategoryInterface Implements CategoryFactoryInterface.getRootInstance
            Return Me.getRootInstance()
        End Function

        Private Function jimpl_CategoryFactoryInterface_getRootInstance_2(ByVal jp0 As AbPath) As CategoryInterface Implements CategoryFactoryInterface.getRootInstance
            Return Me.getRootInstance(jp0)
        End Function

        Private Function jimpl_CategoryFactoryInterface_getRootInstanceFromNode_3(ByVal jp0 As Node) As CategoryInterface Implements CategoryFactoryInterface.getRootInstanceFromNode
            Return Me.getRootInstanceFromNode(jp0)
        End Function

        Private Function jimpl_CategoryFactoryInterface_getInstance_4(ByVal jp0 As CategoryInterface, ByVal jp1 As CategoryInterface, ByVal jp2 As String) As CategoryInterface Implements CategoryFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2)
        End Function

        Private Function jimpl_CategoryFactoryInterface_getInstance_5(ByVal jp0 As CategoryInterface, ByVal jp1 As CategoryInterface, ByVal jp2 As Node) As CategoryInterface Implements CategoryFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2)
        End Function

        Private Function jimpl_CategoryFactoryInterface_getInstance_6(ByVal jp0 As CategoryInterface, ByVal jp1 As CategoryInterface, ByVal jp2 As HashMap) As CategoryInterface Implements CategoryFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

