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

    Public Class DownloadItemsRequestHelper
        Inherits ModifyTable
        Public f_logUtil As LogUtil
        Public f_downloadableItem As DownloadableItem

        Private Sub jfields_DownloadItemsRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_DownloadItemsRequestHelper()
        Dim inventoryTag As HelperTag = CType(hashMap.[get](AbTagData.f_PARENT), HelperTag)
        Dim inventoryItemViewParentTagHelper_ As InventoryItemViewParentTagHelper = InventoryItemViewParentTagHelper.getInstance()
        Dim downloadableInventoryItemView_ As DownloadableInventoryItemView = inventoryItemViewParentTagHelper_.getDownloadableInventoryItemView(inventoryTag)
        Me.f_downloadableItem = downloadableInventoryItemView_.getDownloadableItem()
        End Sub
    

        Public Overloads Overrides Function insert() As String
        Try
            Dim vector As BasicArrayList = Me.f_downloadableItem.toVector()
            DownloadItemsEntityFactory.getInstance().getDownloadItemsEntityInstance().insert(vector)
            Dim success As String = "Successfully inserted " & JR.str(Me.f_downloadableItem.getId()) & " into downloaditems table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "insert()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to insert " & JR.str(Me.f_downloadableItem.getId()) & " into downloaditems table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "inserts()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function delete() As String
        Try
            DownloadItemsEntityFactory.getInstance().getDownloadItemsEntityInstance().delete(Me.f_downloadableItem.getId())
            Dim success As String = "Successfully deleted"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "delete()")
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to delete"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "delete()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function update() As String
        Try
            Dim success As String = "Update Successful"
            Dim values As HashMap = Me.f_downloadableItem.toHashMap()
            DownloadItemsEntityFactory.getInstance().getDownloadItemsEntityInstance().update(values)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(JR.str(Me.f_downloadableItem.getId()) & JR.str(CommonSeps.getInstance().f_SPACE) & JR.str(success), Me, "update()")
            End If
            Return success
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to update: " & JR.str(Me.f_downloadableItem.getId())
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

