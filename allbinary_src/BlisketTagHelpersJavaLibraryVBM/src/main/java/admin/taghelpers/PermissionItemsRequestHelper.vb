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

    Public Class PermissionItemsRequestHelper
        Inherits ModifyTable
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_request As HttpServletRequest
        Public f_id As String
        Public f_enabled As String
        Public f_number As String
        Public f_who As String
        Public f_what As String
        Public f_type As String
        Public f_remoteAddr As String
        Public f_startTime As String
        Public f_endTime As String
        Public f_price As String
        Public f_timeEntered As String
        Public f_lastModified As String

        Private Sub jfields_PermissionItemsRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_PermissionItemsRequestHelper()
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Me.getFormData()
        End Sub
    

        Public Overridable Overloads Sub getFormData()
        Me.f_id = Me.f_request.getParameter(Me.f_basicItemData.f_ID)
        Me.f_number = Me.f_request.getParameter(Me.f_basicItemData.f_NUMBER)
        Me.f_enabled = Me.f_request.getParameter(EntryData.getInstance().f_ENABLE)
        Me.f_who = Me.f_request.getParameter(PermissionItemData.f_WHO)
        Me.f_what = Me.f_request.getParameter(PermissionItemData.f_WHAT)
        Me.f_type = Me.f_request.getParameter(PermissionItemData.f_TYPE)
        Me.f_remoteAddr = Me.f_request.getParameter(PermissionItemData.f_REMOTE_ADDR)
        Me.f_startTime = Me.f_request.getParameter(PermissionItemData.f_START_TIME)
        Me.f_endTime = Me.f_request.getParameter(PermissionItemData.f_END_TIME)
        Me.f_price = Me.f_request.getParameter(Me.f_basicItemData.f_PRICE)
        Me.f_timeEntered = Me.f_request.getParameter(EntryData.getInstance().f_TIMECREATED)
        Me.f_lastModified = Me.f_request.getParameter(EntryData.getInstance().f_LASTMODIFIED)
        End Sub
    

        Public Overloads Function getHashMap() As HashMap
        Dim values As HashMap = StdUtil.getInstance().createHashMap()
        values.put(Me.f_basicItemData.f_ID, Me.f_id)
        values.put(Me.f_basicItemData.f_NUMBER, Me.f_number)
        values.put(EntryData.getInstance().f_ENABLE, Me.f_enabled)
        values.put(PermissionItemData.f_WHO, Me.f_who)
        values.put(PermissionItemData.f_WHAT, Me.f_what)
        values.put(PermissionItemData.f_TYPE, Me.f_type)
        values.put(PermissionItemData.f_REMOTE_ADDR, Me.f_remoteAddr)
        values.put(PermissionItemData.f_START_TIME, Me.f_startTime)
        values.put(PermissionItemData.f_END_TIME, Me.f_endTime)
        values.put(Me.f_basicItemData.f_PRICE, Me.f_price)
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
            values.add(Me.f_number)
            values.add(Me.f_enabled)
            values.add(Me.f_who)
            values.add(Me.f_what)
            values.add(Me.f_type)
            values.add(Me.f_remoteAddr)
            values.add(Me.f_startTime)
            values.add(Me.f_endTime)
            values.add(Me.f_price)
            values.add(time)
            values.add(time)
            PermissionItemsEntityFactory.getInstance().getPermissionItemsEntityInstance().insert(values)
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
            PermissionItemsEntityFactory.getInstance().getPermissionItemsEntityInstance().delete(Me.f_id)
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
            PermissionItemsEntityFactory.getInstance().getPermissionItemsEntityInstance().update(values)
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

