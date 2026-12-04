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

    Public Class StoreFrontsRequestHelper
        Inherits ModifyTable
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_pageContext As PageContext
        Public f_request As HttpServletRequest
        Public f_weblisketSession As WeblisketSession
        Public f_storeName As String
        Public f_modifyingStoreFrontInterface As StoreFrontInterface
        Public f_portion As Portion

        Private Sub jfields_StoreFrontsRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_StoreFrontsRequestHelper()
        Me.f_pageContext = pageContext
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Me.f_weblisketSession = New WeblisketSession(hashMap, pageContext)
        Me.f_portion = New Portion(hashMap)
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_storeName = Me.f_weblisketSession.getStoreName()
        Me.f_modifyingStoreFrontInterface = CType(New StoreFront(Me.f_request), StoreFrontInterface)
        End Sub
    

        Public Overloads Overrides Function update() As String
        Try
            Dim success As String = "Updated Successfully"
            Dim hashMapData As HashMap = Me.f_modifyingStoreFrontInterface.toHashMap()
            StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance().update(hashMapData)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "update()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to update storefronts table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "update()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub sendStoreCreatedEmails()
        Dim storeManagerEmailSubject As String = "Store Manager Nofification For Store: " & JR.str(Me.f_modifyingStoreFrontInterface.getName())
        Dim adminEmailSubject As String = "Admin Notification For Store: " & JR.str(Me.f_modifyingStoreFrontInterface.getName())
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Store Created: ")
        stringBuffer.append(Me.f_modifyingStoreFrontInterface.getName())
        stringBuffer.append(("" & ChrW(10) & "" & ChrW(10) & ""))
        stringBuffer.append(("Click here for the Admin Interface:" & ChrW(10) & ""))
        stringBuffer.append(Me.f_modifyingStoreFrontInterface.getCurrentHomeHostName())
        stringBuffer.append(("/admin/login.jsp" & ChrW(10) & "" & ChrW(10) & ""))
        stringBuffer.append(("Goto Your Store:" & ChrW(10) & ""))
        stringBuffer.append(Me.f_modifyingStoreFrontInterface.getCurrentHomeHostName())
        stringBuffer.append(Me.f_modifyingStoreFrontInterface.getName())
        stringBuffer.append("/index.jsp")
        stringBuffer.append(("" & ChrW(10) & "" & ChrW(10) & ""))
        stringBuffer.append("UserName: ")
        stringBuffer.append(Me.f_weblisketSession.getUserName())
        Dim adminEmailTextBody As String = JR.toString(stringBuffer)
        Dim adminBasicEmailInfo As BasicEmailInfo = CType(New AdminEmailInfo(adminEmailSubject, adminEmailTextBody), BasicEmailInfo)
        Dim storeAdminBasicEmailInfo As BasicEmailInfo = CType(New StoreEmailInfo(Me.f_modifyingStoreFrontInterface, storeManagerEmailSubject, adminEmailTextBody), BasicEmailInfo)
        Dim storeAdminEmailInfo As EmailInfo = New EmailInfo(storeAdminBasicEmailInfo)
        Dim adminEmailInfo_ As EmailInfo = New EmailInfo(adminBasicEmailInfo)
        Dim adminUserEmailEventHandler As UserEmailEventHandler = AdminUserEmailEventHandlerSingletons.getInstance().getInstance(Me.f_abeClientInformation, UserEmailEventNameData.f_STORECREATED)
        Dim storeAdminUserEmailEventHandler As UserEmailEventHandler = StoreAdminUserEmailEventHandlerSingletons.getInstance().getInstance(UserEmailEventNameData.f_STORECREATED, Me.f_abeClientInformation, Me.f_modifyingStoreFrontInterface)
        storeAdminUserEmailEventHandler.receiveEmailInfo(UserEmailEventNameData.f_STORECREATED, storeAdminEmailInfo)
        adminUserEmailEventHandler.receiveEmailInfo(UserEmailEventNameData.f_STORECREATED, adminEmailInfo_)
        End Sub
    

        Public Overridable Overloads Function install() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Intall StoreFront Successfully: ")
            stringBuffer.appendint(Me.f_portion.getCurrent().intValue())
            stringBuffer.append(" of ")
            stringBuffer.appendint(Me.f_portion.getTotal().intValue())
            Dim success As String = JR.toString(stringBuffer)
            Me.f_modifyingStoreFrontInterface.install(Me.f_portion.getCurrent().intValue(), Me.f_portion.getTotal().intValue())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "install()")
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to Install storefront"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "install()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function insert() As String
        Try
            Dim success As String = "Added Successfully"
            Dim values As BasicArrayList = Me.f_modifyingStoreFrontInterface.toVector()
            StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance().insert(values)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "insert()")
            End If
            Return success
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to add storefront"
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
            Dim success As String = "Delete Successfully"
            StoreFrontsEntityFactory.getInstance().getStoreFrontsEntityInstance().delete(Me.f_storeName)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "delete()")
            End If
            Return success
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Dim [error] As String = "Failed to delete storefronts table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "delete()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

