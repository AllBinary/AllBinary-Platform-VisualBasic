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

    Public Class StoreFrontsHelper
        Inherits BasicTable
        Public f_logUtil As LogUtil
        Public f_portion As Portion
        Public f_commonPhoneStrings As CommonPhoneStrings
        Public Const f_CLASS As String = "class"
        Public Const f_TEXT As String = "text"

        Private Sub jfields_StoreFrontsHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonPhoneStrings = CommonPhoneStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_StoreFrontsHelper()
        Me.f_portion = New Portion(hashMap)
        End Sub
    

        Public Overloads Overrides Function drop() As String
        Try
            Dim success As String = StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance().dropTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, Me.f_commonStrings.f_DROP)
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to drop storefronts table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_DROP, e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function create() As String
        Try
            Dim success As String = StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance().createTable()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "create()")
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to create new storefronts table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "create()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function restore() As String
        Try
            Dim success As String = "Restore Successful"
            Dim result As String = AbSqlTableUtil.getInstance().restoreTable(StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance(), Me.f_portion)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "restore()")
            End If
            Return result
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to restore backup"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "restore()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function backup() As String
        Try
            Dim success As String = "Restore Successful"
            Dim result As String = AbSqlTableUtil.getInstance().backupTable(StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "backup()")
            End If
            Return result
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Dim [error] As String = "Failed to make backup"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "backup()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function generateSelect() As String
        Try
            Dim success As String = CommonSeps.getInstance().f_SPACE
            Dim storeNamesVector As BasicArrayList = StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance().getStoreFrontNames()
            Dim storeSelect As HtmlSelect = New HtmlSelect(StringUtil.getInstance().f_EMPTY_STRING, Me.f_commonPhoneStrings.f_ONE, StoreFrontData.getInstance().f_SELECTSTORENAME, StringUtil.getInstance().f_EMPTY_STRING)
            storeSelect.addAttribute(StoreFrontsHelper.f_CLASS, StoreFrontsHelper.f_TEXT)
            Dim size As Integer = storeNamesVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim storeName As String = CType(storeNamesVector.[get](index), String)
                storeSelect.addOption(storeName)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            success = JR.str(success) & JR.str(storeSelect)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "generateSelect()")
            End If
            Return success
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Dim [error] As String = "Failed to generate storefronts select"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "generateSelect()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

