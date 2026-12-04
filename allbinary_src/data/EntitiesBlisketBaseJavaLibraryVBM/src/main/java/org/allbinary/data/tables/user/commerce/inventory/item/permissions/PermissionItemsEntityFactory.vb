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

    Public Class PermissionItemsEntityFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As PermissionItemsEntityFactory

        Shared Sub New()
            PermissionItemsEntityFactory.f_instance = New PermissionItemsEntityFactory()
        End Sub

        Private Sub jfields_PermissionItemsEntityFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As PermissionItemsEntityFactory
        Return PermissionItemsEntityFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_PermissionItemsEntityFactory()
        End Sub
    

        Public Shared Overloads Function getPermissionItemsEntityInstance() As PermissionItemsEntity
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            Return New PermissionItemsEntity()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_ENTITYFACTORYERROR) Then
                logUtil_.put(commonStrings_.f_EXCEPTION, "PermissionItemsEntityFactory", commonStrings_.f_GET_INSTANCE, e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

