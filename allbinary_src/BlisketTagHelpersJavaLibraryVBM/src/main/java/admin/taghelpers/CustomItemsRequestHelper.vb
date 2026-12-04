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

    Public Class CustomItemsRequestHelper
        Inherits ModifyTable
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_request As HttpServletRequest
        Public f_id As String
        Public f_className As String
        Public f_packageName As String
        Public f_timeEntered As String
        Public f_lastModified As String

        Private Sub jfields_CustomItemsRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_CustomItemsRequestHelper()
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Me.getFormData()
        End Sub
    

        Public Overridable Overloads Sub getFormData()
        Me.f_id = Me.f_request.getParameter(Me.f_basicItemData.f_ID)
        Me.f_className = Me.f_request.getParameter(DynamicObjectData.f_NAME)
        Me.f_packageName = Me.f_request.getParameter(CustomItemData.f_PACKAGE)
        Me.f_timeEntered = Me.f_request.getParameter(EntryData.getInstance().f_TIMECREATED)
        Me.f_lastModified = Me.f_request.getParameter(EntryData.getInstance().f_LASTMODIFIED)
        End Sub
    

        Public Overloads Function getHashMap() As HashMap
        Dim values As HashMap = StdUtil.getInstance().createHashMap()
        values.put(Me.f_basicItemData.f_ID, Me.f_id)
        values.put(DynamicObjectData.f_NAME, Me.f_className)
        values.put(CustomItemData.f_PACKAGE, Me.f_packageName)
        Dim calendar_ As Calendar = Calendar.getInstance()
        Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
        values.put(EntryData.getInstance().f_LASTMODIFIED, time)
        Return values
        End Function
    

        Public Overloads Overrides Function insert() As String
        Try
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim time As String = JString.newString(JR.toString(JR.boxLong(calendar_.getTimeInMillis())))
            Dim values As BasicArrayList = New BasicArrayListD()
            values.add(Me.f_id)
            values.add(Me.f_className)
            values.add(Me.f_packageName)
            values.add(time)
            values.add(time)
            CustomItemsEntityFactory.getInstance().getCustomItemsEntityInstance().insert(values)
            Dim success As String = "Successfully inserted " & JR.str(Me.f_id) & " into items table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "insert()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to insert " & JR.str(Me.f_id) & " into items table"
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
            CustomItemsEntityFactory.getInstance().getCustomItemsEntityInstance().delete(Me.f_id)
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
            Dim success As String = "Update Pricing Successful"
            Dim values As HashMap = Me.getHashMap()
            CustomItemsEntityFactory.getInstance().getCustomItemsEntityInstance().update(values)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_id).append(CommonSeps.getInstance().f_SPACE).append(success)), Me, "update()")
            End If
            Return success
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to update: " & JR.str(Me.f_id)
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

