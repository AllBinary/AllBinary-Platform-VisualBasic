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

    Public Class AffiliateUser
        Inherits User
        Public f_affiliateSales As AffiliateSales
    

        Public Sub New()
            MyBase.New()
        
        Me.f_affiliateSales = New AffiliateSales()
        End Sub
    

        Public Sub New(ByVal userHashMap As HashMap)
            MyBase.New(userHashMap)
        
        Me.f_affiliateSales = New AffiliateSales()
        End Sub
    

        Public Overloads Overrides Sub validateSession(ByVal weblisketSession As WeblisketSessionInterface)
        MyBase.validateSession(weblisketSession)
        Me.updateSession(weblisketSession)
        End Sub
    

        Public Overloads Overrides Sub updateSession(ByVal weblisketSession As WeblisketSessionInterface)
        weblisketSession.setStoreName(Me.getPermissions())
        End Sub
    

        Public Overloads Overrides Function isSessionValid() As Object
        Return Me.f_affiliateSales.isValid()
        End Function
    End Class

End Namespace

