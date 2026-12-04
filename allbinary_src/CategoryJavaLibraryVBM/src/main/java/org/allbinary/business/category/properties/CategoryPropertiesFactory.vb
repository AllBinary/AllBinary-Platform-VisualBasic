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

    Public Class CategoryPropertiesFactory
        Implements CategoryPropertiesFactoryInterface
        Public f_logUtil As LogUtil
        Public f_categoryPropertiesInterface As CategoryPropertiesInterface

        Private Sub jfields_CategoryPropertiesFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal name As String)
            Me.jfields_CategoryPropertiesFactory()
        Me.f_categoryPropertiesInterface = CType(New CategoryProperties(name), CategoryPropertiesInterface)
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_CategoryPropertiesFactory()
        Me.f_categoryPropertiesInterface = CType(New CategoryProperties(node_), CategoryPropertiesInterface)
        End Sub
    

        Public Sub New(ByVal categoryPropertiesHashMap As HashMap)
            Me.jfields_CategoryPropertiesFactory()
        Me.f_categoryPropertiesInterface = CType(New CategoryProperties(categoryPropertiesHashMap), CategoryPropertiesInterface)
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

