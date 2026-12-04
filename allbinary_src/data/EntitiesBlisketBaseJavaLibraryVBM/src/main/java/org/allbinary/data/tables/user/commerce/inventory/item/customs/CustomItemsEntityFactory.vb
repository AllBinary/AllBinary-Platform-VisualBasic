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

    Public Class CustomItemsEntityFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As CustomItemsEntityFactory

        Shared Sub New()
            CustomItemsEntityFactory.f_instance = New CustomItemsEntityFactory()
        End Sub

        Private Sub jfields_CustomItemsEntityFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CustomItemsEntityFactory
        Return CustomItemsEntityFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_CustomItemsEntityFactory()
        End Sub
    

        Public Overridable Overloads Function getCustomItemsEntityInstance() As CustomItemsEntity
        Try
            Return New CustomItemsEntity()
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
    End Class

End Namespace

