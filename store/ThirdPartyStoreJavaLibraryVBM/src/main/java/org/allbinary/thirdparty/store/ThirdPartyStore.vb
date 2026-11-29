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

    Public Class ThirdPartyStore
        Public f_authorized As Boolean
        Public f_name As String
    

        Public Sub New(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Sub authorize(ByVal clientInformationInterface As AbeClientInformationInterface)
        End Sub
    

        Public Overridable Overloads Function isAuthorized() As Boolean
        Return Me.f_authorized
        End Function
    

        Public Overridable Overloads Sub setAuthorized(ByVal authorized As Boolean)
        Me.f_authorized = authorized
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    End Class

End Namespace

