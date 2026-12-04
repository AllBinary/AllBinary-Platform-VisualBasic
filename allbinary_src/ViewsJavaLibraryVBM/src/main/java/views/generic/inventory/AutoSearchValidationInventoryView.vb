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

    Public Class AutoSearchValidationInventoryView
        Inherits InventorySearch
    

        Public Sub New(ByVal searchRequest_ As SearchRequest)
            MyBase.New(searchRequest_)
        
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Return True
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Return Nothing
        End Function
    End Class

End Namespace

