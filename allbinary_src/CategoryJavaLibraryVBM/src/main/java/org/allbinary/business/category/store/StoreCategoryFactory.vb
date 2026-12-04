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

    Public Class StoreCategoryFactory
        Inherits CategoryAbstractFactory
        Implements CategoryFactoryInterface
        Public f_logUtil As LogUtil
        Public f_transformInfoInterface As TransformInfoInterface

        Private Sub jfields_StoreCategoryFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            Me.jfields_StoreCategoryFactory()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "StoreCategoryFactory(TransformInfoInterface transformInfoInterface)")
        End If
        Me.f_transformInfoInterface = transformInfoInterface_
        End Sub
    

        Public Overloads Overrides Function getRootInstance() As CategoryInterface
        Try
            Dim categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface = CType(New RootStoreCategoryPropertiesFactory(Me.f_transformInfoInterface), CategoryPropertiesFactoryInterface)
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
    

        Public Overloads Overrides Function getRootInstance(ByVal categoryPath As AbPath) As CategoryInterface
        Try
            Dim level As Integer = CategoryUtil.getPathLevel(categoryPath)
            Dim categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface = CType(New RootStoreCategoryPropertiesFactory(Me.f_transformInfoInterface, categoryPath), CategoryPropertiesFactoryInterface)
            Return CType(New Category(categoryPropertiesFactoryInterface_, level), CategoryInterface)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_ENTITYFACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getInstance(String, int)", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function getRootInstanceFromNode(ByVal node_ As Node) As CategoryInterface
        Try
            Dim categoryPropertiesFactoryInterface_ As CategoryPropertiesFactoryInterface = CType(New RootStoreCategoryPropertiesFactory(Me.f_transformInfoInterface, node_), CategoryPropertiesFactoryInterface)
            Dim categoryPath As AbPath = New AbPath(CategoryUtil.getNameFromNode(node_), StringUtil.getInstance().f_EMPTY_STRING)
            Dim level As Integer = CategoryUtil.getPathLevel(categoryPath)
            Return CType(New Category(categoryPropertiesFactoryInterface_, level), CategoryInterface)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_ENTITYFACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getInstance(String, int)", e)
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

