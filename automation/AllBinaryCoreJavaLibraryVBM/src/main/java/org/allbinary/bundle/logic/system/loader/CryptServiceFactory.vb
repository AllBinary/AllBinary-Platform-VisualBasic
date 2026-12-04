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

    Public Class CryptServiceFactory
        Implements ServiceFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_cryptService As CryptService

        Private Sub jfields_CryptServiceFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_cryptService = New CryptService()
        End Sub
    

        Public Sub New()
            Me.jfields_CryptServiceFactory()
        End Sub
    

        Public Overridable Overloads Function getService(ByVal bundle_ As Bundle, ByVal registration As ServiceRegistration) As Object
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getService")
        Return Me.f_cryptService
        End Function
    

        Public Overridable Overloads Sub ungetService(ByVal bundle_ As Bundle, ByVal registration As ServiceRegistration, ByVal service As Object)
        End Sub
    End Class

End Namespace

