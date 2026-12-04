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

    Public Interface ValidationInterface
        Overloads Function isValid() As Object
        Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Overloads Function toValidationInfoDoc() As Document
        Overloads Function validationInfo() As String
    End Interface

End Namespace

