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

    Public Class InventoryRequestHelper
        Inherits ModifyTable
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_itemInterface As ItemInterface

        Private Sub jfields_InventoryRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_InventoryRequestHelper()
        Dim inventoryTag As HelperTag = CType(propertiesHashMap.[get](AbTagData.f_PARENT), HelperTag)
        Dim itemView As InventoryItemView = InventoryItemViewParentTagHelper.getInstance().getInventoryItemView(inventoryTag)
        Me.f_itemInterface = itemView.getItemInterface()
        End Sub
    

        Public Overloads Overrides Function insert() As String
        Try
            Dim dataMappingInterface As TableMappingInterface = CType(Me.getItemInterface(), TableMappingInterface)
            Dim values As BasicArrayList = dataMappingInterface.toVector()
            InventoryEntityFactory.getInstance().getInventoryEntityInstance().insert(values)
            Dim success As String = "Successfully Added Product"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "insert()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to add item to Inventory"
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
            Dim dataMappingInterface As TableMappingInterface = CType(Me.getItemInterface(), TableMappingInterface)
            Dim id_ As String = CType(dataMappingInterface.getKey(), String)
            InventoryEntityFactory.getInstance().getInventoryEntityInstance().deleteWhere(Me.f_basicItemData.f_ID, id_)
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Successfully Removed the item with ")
            stringBuffer.append(Me.f_basicItemData.f_ID)
            stringBuffer.append("=")
            stringBuffer.append(id_)
            stringBuffer.append(" from to the Inventory table")
            Dim success As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to remove item with from Inventory"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_tagStrings.f_DO_START_TAG, e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function update() As String
        Try
            Me.delete()
            Me.insert()
            Dim success As String = "Item Successfully Updated"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "update()")
            End If
            Return success
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed To Update Item"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "update()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getItemInterface() As ItemInterface
        Return Me.f_itemInterface
        End Function
    End Class

End Namespace

