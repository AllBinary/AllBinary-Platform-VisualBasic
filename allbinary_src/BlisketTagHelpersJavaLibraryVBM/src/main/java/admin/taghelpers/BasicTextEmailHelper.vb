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

    Public Class BasicTextEmailHelper
        Inherits TagHelper
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_hashMap As HashMap
        Public f_pageContext As PageContext

        Private Sub jfields_BasicTextEmailHelper()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_BasicTextEmailHelper()
        Me.f_pageContext = pageContext
        Me.f_hashMap = hashMap
        End Sub
    

        Public Overridable Overloads Sub send()
        Dim adminEmailSubject As String = CType(Me.f_hashMap.[get]("Subject"), String)
        Dim adminEmailTextBody As String = CType(Me.f_hashMap.[get]("Body"), String)
        Dim adminBasicEmailInfo As BasicEmailInfo = CType(New AdminEmailInfo(adminEmailSubject, adminEmailTextBody), BasicEmailInfo)
        Dim adminEmailInfo_ As EmailInfo = New EmailInfo(adminBasicEmailInfo)
        Dim adminUserEmailEventHandler As UserEmailEventHandler = AdminUserEmailEventHandlerSingletons.getInstance().getInstance(Me.f_abeClientInformation, UserEmailEventNameData.f_INSTALLER)
        adminUserEmailEventHandler.receiveEmailInfo(UserEmailEventNameData.f_INSTALLER, adminEmailInfo_)
        End Sub
    End Class

End Namespace

