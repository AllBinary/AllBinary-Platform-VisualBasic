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

    Public Class EditCssStyleValidation
        Inherits CssStyleValidation
        Implements ValidationInterface, DomNodeInterface
    

        Public Sub New()
        End Sub
    

        Public Sub New(ByVal document_ As Document)
            MyBase.New(document_)
        
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            MyBase.New(hashMap)
        
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Return MyBase.isValid()
        End Function
    

        Public Overloads Overrides Function validationInfo() As String
        Return MyBase.validationInfo()
        End Function
    

        Public Overloads Overrides Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overloads Overrides Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overloads Overrides Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(StylesData.getInstance().f_NAME)
        Dim styleNode As Node = document_.createElement(StyleData.getInstance().f_NAME)
        node_.appendChild(styleNode)
        styleNode.appendChild(New ColorsView().toXmlNode(document_))
        Dim size As Integer = Me.f_cssStyleElementVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim styleDomNodeInterface As DomNodeInterface = CType(Me.f_cssStyleElementVector.[get](i), DomNodeInterface)
            styleNode.appendChild(styleDomNodeInterface.toXmlNode(document_))
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return node_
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

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

