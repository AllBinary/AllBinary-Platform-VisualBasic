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

    Public Class UserEmailEventNameData
        Public f_eventNameId As Integer
        Public f_eventHandlerName As String
        Public Shared f_userNameEvenNameHashMap As HashMap
        Public Shared f_nextId As Integer
        Public Shared f_INSTALLER As UserEmailEventNameData
        Public Shared f_EXCEPTION As UserEmailEventNameData
        Public Shared f_LOGGEDEXCEPTION As UserEmailEventNameData
        Public Shared f_ERROR As UserEmailEventNameData
        Public Shared f_OUTOFMEMORY As UserEmailEventNameData
        Public Shared f_ADMINGENERATINGSTATICPAGES As UserEmailEventNameData
        Public Shared f_STOREERROROCCURRED As UserEmailEventNameData
        Public Shared f_STOREOUTOFMEMORY As UserEmailEventNameData
        Public Shared f_STORECREATED As UserEmailEventNameData
        Public Shared f_STOREOPENED As UserEmailEventNameData
        Public Shared f_STORECLOSED As UserEmailEventNameData
        Public Shared f_STOREGENERATINGSTATICPAGES As UserEmailEventNameData
        Public Shared f_PRODUCTISOUT As UserEmailEventNameData
        Public Shared f_PRODUCTISAVAILABLE As UserEmailEventNameData
        Public Shared f_PRODUCTISOLD As UserEmailEventNameData
        Public Shared f_PRODUCTISONSALE As UserEmailEventNameData
        Public Shared f_PRODUCTSALEISOVER As UserEmailEventNameData
        Public Shared f_ORDERPREPROCESSING As UserEmailEventNameData
        Public Shared f_ORDERPROCESSING As UserEmailEventNameData
        Public Shared f_ORDERCANCELLED As UserEmailEventNameData
        Public Shared f_ORDERPARTIALLYSHIPPED As UserEmailEventNameData
        Public Shared f_ORDERSHIPPED As UserEmailEventNameData
        Public Shared f_QUOTEREQUEST As UserEmailEventNameData
        Public Shared f_NEWPASSWORD As UserEmailEventNameData

        Shared Sub New()
            UserEmailEventNameData.f_userNameEvenNameHashMap = StdUtil.getInstance().createHashMap()
            UserEmailEventNameData.f_nextId = 0
            UserEmailEventNameData.f_INSTALLER = New UserEmailEventNameData("Installer")
            UserEmailEventNameData.f_EXCEPTION = New UserEmailEventNameData("Exception")
            UserEmailEventNameData.f_LOGGEDEXCEPTION = New UserEmailEventNameData("Logged Exception")
            UserEmailEventNameData.f_ERROR = New UserEmailEventNameData("Error")
            UserEmailEventNameData.f_OUTOFMEMORY = New UserEmailEventNameData("Out Of Memory Error")
            UserEmailEventNameData.f_ADMINGENERATINGSTATICPAGES = New UserEmailEventNameData("Admin Generating Static Pages")
            UserEmailEventNameData.f_STOREERROROCCURRED = New UserEmailEventNameData("Store Error Occurred")
            UserEmailEventNameData.f_STOREOUTOFMEMORY = New UserEmailEventNameData("Store Out Of Memory Error")
            UserEmailEventNameData.f_STORECREATED = New UserEmailEventNameData("Store Created")
            UserEmailEventNameData.f_STOREOPENED = New UserEmailEventNameData("Store Opened")
            UserEmailEventNameData.f_STORECLOSED = New UserEmailEventNameData("Store Closed")
            UserEmailEventNameData.f_STOREGENERATINGSTATICPAGES = New UserEmailEventNameData("Store Generating Static Pages")
            UserEmailEventNameData.f_PRODUCTISOUT = New UserEmailEventNameData("Product Is Out")
            UserEmailEventNameData.f_PRODUCTISAVAILABLE = New UserEmailEventNameData("Product Is Available")
            UserEmailEventNameData.f_PRODUCTISOLD = New UserEmailEventNameData("Product Is Old")
            UserEmailEventNameData.f_PRODUCTISONSALE = New UserEmailEventNameData("Product Is On Sale")
            UserEmailEventNameData.f_PRODUCTSALEISOVER = New UserEmailEventNameData("Product Sale Is Over")
            UserEmailEventNameData.f_ORDERPREPROCESSING = New UserEmailEventNameData(OrderHistoryData.f_PREPROCESSING)
            UserEmailEventNameData.f_ORDERPROCESSING = New UserEmailEventNameData(OrderHistoryData.f_PROCESSING)
            UserEmailEventNameData.f_ORDERCANCELLED = New UserEmailEventNameData(OrderHistoryData.f_CANCELLED)
            UserEmailEventNameData.f_ORDERPARTIALLYSHIPPED = New UserEmailEventNameData(OrderHistoryData.f_PARTIALLYSHIPPED)
            UserEmailEventNameData.f_ORDERSHIPPED = New UserEmailEventNameData(OrderHistoryData.f_SHIPPED)
            UserEmailEventNameData.f_QUOTEREQUEST = New UserEmailEventNameData("Quote Request")
            UserEmailEventNameData.f_NEWPASSWORD = New UserEmailEventNameData("New Password")
        End Sub
    

        Public Sub New(ByVal eventHandlerName As String)
        Me.f_eventHandlerName = eventHandlerName
        Me.initNextId()
        UserEmailEventNameData.f_userNameEvenNameHashMap.put(Me.f_eventHandlerName, Me)
        End Sub
    

        Public Overloads Sub initNextId()
        Me.f_eventNameId = UserEmailEventNameData.f_nextId
        UserEmailEventNameData.f_nextId += 1
        End Sub
    

        Public Overridable Overloads Function isEvent(ByVal userEmailEventNameString As String) As Boolean
        Return UserEmailEventNameData.f_userNameEvenNameHashMap.containsKey(userEmailEventNameString)
        End Function
    

        Public Shared Overloads Function getInstance(ByVal userEmailEventNameString As String) As UserEmailEventNameData
        Dim userEmailEventNameData_ As UserEmailEventNameData = CType(UserEmailEventNameData.f_userNameEvenNameHashMap.[get](userEmailEventNameString), UserEmailEventNameData)
        If userEmailEventNameData_ Is Nothing Then
            Throw JR.toThrow(New JException())
        Else
            Return userEmailEventNameData_
        End If
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.f_eventHandlerName
        End Function
    End Class

End Namespace

