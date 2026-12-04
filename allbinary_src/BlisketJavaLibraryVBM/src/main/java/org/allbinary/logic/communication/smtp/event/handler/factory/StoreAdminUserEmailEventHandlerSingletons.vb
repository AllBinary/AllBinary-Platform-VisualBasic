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

    Public Class StoreAdminUserEmailEventHandlerSingletons
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_userEmailEventHandlerHashMap As HashMap
        Public Shared f_instance As StoreAdminUserEmailEventHandlerSingletons

        Shared Sub New()
            StoreAdminUserEmailEventHandlerSingletons.f_instance = New StoreAdminUserEmailEventHandlerSingletons()
        End Sub

        Private Sub jfields_StoreAdminUserEmailEventHandlerSingletons()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_userEmailEventHandlerHashMap = StdUtil.getInstance().createHashMap()
        End Sub
    

        Public Shared Overloads Function getInstance() As StoreAdminUserEmailEventHandlerSingletons
        Return StoreAdminUserEmailEventHandlerSingletons.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StoreAdminUserEmailEventHandlerSingletons()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal userEmailEventNameData_ As UserEmailEventNameData, ByVal abeClientInformation As AbeClientInformationInterface, ByVal storeFrontInterface_ As StoreFrontInterface) As UserEmailEventHandler
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_GET_INSTANCE)
        End If
        Dim userEmailEventHandler_ As UserEmailEventHandler = CType(Me.f_userEmailEventHandlerHashMap.[get](userEmailEventNameData_), UserEmailEventHandler)
        If userEmailEventHandler_ Is Nothing Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("Creating New Named UserEmailEventHandler", Me, Me.f_commonStrings.f_GET_INSTANCE)
            End If
            Dim userVector As BasicArrayList = UserEntityFactory.getInstance().getStoreManagers(storeFrontInterface_)
            Dim newUserEmailEventHandler As UserEmailEventHandler = EmailEventHandlerUtil.getInstance().getEventHandler(abeClientInformation, userEmailEventNameData_, userVector)
            Me.f_userEmailEventHandlerHashMap.put(userEmailEventNameData_, newUserEmailEventHandler)
            Return newUserEmailEventHandler
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("Returning existing UserEmailEventHandler", Me, Me.f_commonStrings.f_GET_INSTANCE)
            End If
            Return userEmailEventHandler_
        End If
        End Function
    End Class

End Namespace

