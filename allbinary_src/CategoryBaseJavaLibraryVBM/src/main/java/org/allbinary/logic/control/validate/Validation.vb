' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class Validation
        Implements ValidationInterface
        Public f_commonStrings As CommonStrings

        Public Sub New()
            Me.jfields_Validation()
        End Sub

        Private Sub jfields_Validation()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Function jimpl_ValidationInterface_isValid_1() As Object Implements ValidationInterface.isValid
            Return Me.isValid()
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoNode_2(ByVal jp0 As Document) As Node Implements ValidationInterface.toValidationInfoNode
            Return Me.toValidationInfoNode(jp0)
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoDoc_3() As Document Implements ValidationInterface.toValidationInfoDoc
            Return Me.toValidationInfoDoc()
        End Function

        Private Function jimpl_ValidationInterface_validationInfo_4() As String Implements ValidationInterface.validationInfo
            Return Me.validationInfo()
        End Function
    End Class

End Namespace

