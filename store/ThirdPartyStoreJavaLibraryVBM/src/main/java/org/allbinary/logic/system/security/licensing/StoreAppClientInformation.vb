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

    Public Class StoreAppClientInformation
        Inherits AbeClientInformation
        Implements LongArrayIdentifierInterface
        Public f_longArrayIdentifier As Long()
    

        Public Sub New(ByVal name As String, ByVal version As String, ByVal specialName As String, ByVal shortName As String, ByVal longArrayIdentifier As Long())
            MyBase.New(name, version, specialName, shortName)
        
        Me.f_longArrayIdentifier = longArrayIdentifier
        End Sub
    

        Public Overridable Overloads Function getLongArrayIdentifier() As Long()
        Return Me.f_longArrayIdentifier
        End Function

        Private Function jimpl_LongArrayIdentifierInterface_getLongArrayIdentifier_1() As Long() Implements LongArrayIdentifierInterface.getLongArrayIdentifier
            Return Me.getLongArrayIdentifier()
        End Function
    End Class

End Namespace

