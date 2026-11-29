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

    Public Class OrderStatusEmail
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_orderHistory As OrderHistory
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_user As UserInterface

        Private Sub jfields_OrderStatusEmail()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal orderHistory As OrderHistory)
            Me.jfields_OrderStatusEmail()
        Me.f_abeClientInformation = abeClientInformation
        Me.f_orderHistory = orderHistory
        Dim storeName As String = orderHistory.getStoreName()
        Me.f_storeFrontInterface = StoreFrontFactory.getInstance(storeName)
        Me.f_user = UserEntityFactory.getInstance().getUser(orderHistory.getUserName())
        End Sub
    

        Public Overridable Overloads Sub process()
        Me.notifyStoreAdmin()
        Me.notifyUser()
        End Sub
    

        Public Overloads Sub notifyStoreAdmin()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("Order Email", Me, "emailStoreAdmin")
            End If
            Dim adminEmailSubject As String = "Order " & JR.str(Me.f_orderHistory.getStatus()) & " Attempt"
            Dim adminEmailTextBody As String = "Order attempt: " & JR.str(Me.f_orderHistory.getId()) & " Preprocessing by: " & JR.str(Me.f_user.getUserName())
            Dim adminBasicEmailInfo As BasicEmailInfo = CType(New AdminEmailInfo(adminEmailSubject, adminEmailTextBody), BasicEmailInfo)
            Dim storeAdminBasicEmailInfo As BasicEmailInfo = CType(New StoreEmailInfo(Me.f_storeFrontInterface, adminEmailSubject, adminEmailTextBody), BasicEmailInfo)
            Dim storeAdminEmailInfo As EmailInfo = New EmailInfo(storeAdminBasicEmailInfo)
            Dim adminEmailInfo As EmailInfo = New EmailInfo(adminBasicEmailInfo)
            Dim userEmailEventNameData As UserEmailEventNameData = UserEmailEventNameData.getInstance(Me.f_orderHistory.getStatus())
            Dim adminUserEmailEventHandler As UserEmailEventHandler = AdminUserEmailEventHandlerSingletons.getInstance().getInstance(Me.f_abeClientInformation, userEmailEventNameData)
            Dim storeAdminUserEmailEventHandler As UserEmailEventHandler = StoreAdminUserEmailEventHandlerSingletons.getInstance().getInstance(userEmailEventNameData, Me.f_abeClientInformation, Me.f_storeFrontInterface)
            storeAdminUserEmailEventHandler.receiveEmailInfo(userEmailEventNameData, storeAdminEmailInfo)
            adminUserEmailEventHandler.receiveEmailInfo(userEmailEventNameData, adminEmailInfo)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "emailAdmin", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub notifyUser()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("Email User", Me, "notifyUser()")
            End If
            Dim subject As String = "Order " & JR.str(Me.f_orderHistory.getStatus()) & " Attempt"
            Dim textBody As String = "Order attempt: " & JR.str(Me.f_orderHistory.getId()) & " Preprocessing by: " & JR.str(Me.f_user.getUserName())
            Dim basicEmailInfo As BasicEmailInfo = CType(New StoreEmailInfo(Me.f_storeFrontInterface, subject, textBody), BasicEmailInfo)
            Dim emailInfo As EmailInfo = New EmailInfo(basicEmailInfo)
            Dim userEmailEventNameData As UserEmailEventNameData = UserEmailEventNameData.getInstance(Me.f_orderHistory.getStatus())
            Dim userEmailEventHandler As UserEmailEventHandler = UserEmailEventHandlerSingletons.getInstance().getInstance(Me.f_abeClientInformation, userEmailEventNameData, Me.f_user)
            userEmailEventHandler.receiveEmailInfo(userEmailEventNameData, emailInfo)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "notifyUser", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

