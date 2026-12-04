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

    Public Class BasicGroupItemsRequestHelper
        Inherits ModifyTable
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_request As HttpServletRequest
        Public f_id As String
        Public f_itemOne As String
        Public f_itemTwo As String
        Public f_itemThree As String
        Public f_itemFour As String
        Public f_itemFive As String
        Public f_itemSix As String
        Public f_itemSeven As String
        Public f_itemEight As String
        Public f_itemNine As String
        Public f_itemTen As String
        Public f_timeEntered As String
        Public f_lastModified As String

        Private Sub jfields_BasicGroupItemsRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_BasicGroupItemsRequestHelper()
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Me.getFormData()
        End Sub
    

        Public Overridable Overloads Sub getFormData()
        Me.f_id = Me.f_request.getParameter(Me.f_basicItemData.f_ID)
        Me.f_itemOne = Me.f_request.getParameter(BasicGroupItemData.f_ITEM_ONE)
        Me.f_itemTwo = Me.f_request.getParameter(BasicGroupItemData.f_ITEM_TWO)
        Me.f_itemThree = Me.f_request.getParameter(BasicGroupItemData.f_ITEM_THREE)
        Me.f_itemFour = Me.f_request.getParameter(BasicGroupItemData.f_ITEM_FOUR)
        Me.f_itemFive = Me.f_request.getParameter(BasicGroupItemData.f_ITEM_FIVE)
        Me.f_itemSix = Me.f_request.getParameter(BasicGroupItemData.f_ITEM_SIX)
        Me.f_itemSeven = Me.f_request.getParameter(BasicGroupItemData.f_ITEM_SEVEN)
        Me.f_itemEight = Me.f_request.getParameter(BasicGroupItemData.f_ITEM_EIGHT)
        Me.f_itemNine = Me.f_request.getParameter(BasicGroupItemData.f_ITEM_NINE)
        Me.f_itemTen = Me.f_request.getParameter(BasicGroupItemData.f_ITEM_TEN)
        Me.f_timeEntered = Me.f_request.getParameter(EntryData.getInstance().f_TIMECREATED)
        Me.f_lastModified = Me.f_request.getParameter(EntryData.getInstance().f_LASTMODIFIED)
        End Sub
    

        Public Overloads Function getHashMap() As HashMap
        Dim values As HashMap = StdUtil.getInstance().createHashMap()
        values.put(Me.f_basicItemData.f_ID, Me.f_id)
        values.put(BasicGroupItemData.f_ITEM_ONE, Me.f_itemOne)
        values.put(BasicGroupItemData.f_ITEM_TWO, Me.f_itemTwo)
        values.put(BasicGroupItemData.f_ITEM_THREE, Me.f_itemThree)
        values.put(BasicGroupItemData.f_ITEM_FOUR, Me.f_itemFour)
        values.put(BasicGroupItemData.f_ITEM_FIVE, Me.f_itemFive)
        values.put(BasicGroupItemData.f_ITEM_SIX, Me.f_itemSix)
        values.put(BasicGroupItemData.f_ITEM_SEVEN, Me.f_itemSeven)
        values.put(BasicGroupItemData.f_ITEM_EIGHT, Me.f_itemEight)
        values.put(BasicGroupItemData.f_ITEM_NINE, Me.f_itemNine)
        values.put(BasicGroupItemData.f_ITEM_TEN, Me.f_itemTen)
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
            values.add(Me.f_itemOne)
            values.add(Me.f_itemTwo)
            values.add(Me.f_itemThree)
            values.add(Me.f_itemFour)
            values.add(Me.f_itemFive)
            values.add(Me.f_itemSix)
            values.add(Me.f_itemSeven)
            values.add(Me.f_itemEight)
            values.add(Me.f_itemNine)
            values.add(Me.f_itemTen)
            values.add(time)
            values.add(time)
            BasicGroupItemsEntityFactory.getInstance().getBasicGroupItemsEntityInstance().insert(values)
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
            BasicGroupItemsEntityFactory.getInstance().getBasicGroupItemsEntityInstance().delete(Me.f_id)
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
            BasicGroupItemsEntityFactory.getInstance().getBasicGroupItemsEntityInstance().update(values)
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

