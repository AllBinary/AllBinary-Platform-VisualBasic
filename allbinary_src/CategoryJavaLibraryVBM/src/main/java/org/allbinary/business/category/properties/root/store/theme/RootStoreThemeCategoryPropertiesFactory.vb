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

    Public Class RootStoreThemeCategoryPropertiesFactory
        Implements CategoryPropertiesFactoryInterface
        Public f_logUtil As LogUtil
        Public f_categoryPropertiesInterface As CategoryPropertiesInterface

        Private Sub jfields_RootStoreThemeCategoryPropertiesFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            Me.jfields_RootStoreThemeCategoryPropertiesFactory()
        Me.f_categoryPropertiesInterface = CType(New RootStoreThemeCategoryProperties(transformInfoInterface_), CategoryPropertiesInterface)
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal abPath_ As AbPath)
            Me.jfields_RootStoreThemeCategoryPropertiesFactory()
        Me.f_categoryPropertiesInterface = CType(New RootStoreThemeCategoryProperties(transformInfoInterface_, abPath_), CategoryPropertiesInterface)
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal node_ As Node)
            Me.jfields_RootStoreThemeCategoryPropertiesFactory()
        Me.f_categoryPropertiesInterface = CType(New RootStoreThemeCategoryProperties(transformInfoInterface_, node_), CategoryPropertiesInterface)
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal categoryPropertiesHashMap As HashMap)
            Me.jfields_RootStoreThemeCategoryPropertiesFactory()
        Me.f_categoryPropertiesInterface = CType(New RootStoreThemeCategoryProperties(transformInfoInterface_, categoryPropertiesHashMap), CategoryPropertiesInterface)
        End Sub
    

        Public Overridable Overloads Function getInstance() As CategoryPropertiesInterface
        Try
            Return CType(Me.f_categoryPropertiesInterface, CategoryPropertiesInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_ENTITYFACTORYERROR) Then
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_CategoryPropertiesFactoryInterface_getInstance_1() As CategoryPropertiesInterface Implements CategoryPropertiesFactoryInterface.getInstance
            Return Me.getInstance()
        End Function
    End Class

End Namespace

