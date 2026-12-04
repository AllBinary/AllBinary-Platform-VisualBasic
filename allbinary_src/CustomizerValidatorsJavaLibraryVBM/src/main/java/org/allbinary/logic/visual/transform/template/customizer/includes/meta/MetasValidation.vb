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
' II
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class MetasValidation
        Inherits Validation
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_metaValidationVector As BasicArrayList

        Private Sub jfields_MetasValidation()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal storeName As String)
            Me.jfields_MetasValidation()
        Me.f_storeFrontInterface = StoreFrontFactory.getInstance(storeName)
        Me.f_metaValidationVector = New BasicArrayListD()
        Dim contentValue As String = JR.str(Me.f_storeFrontInterface.getName()) & " E-Commerce Site"
        Dim keywordsMetaValidation As MetaValidation = New MetaValidation(HtmlMetaAttributeDataFactory.getInstance().f_NAME, "Keywords", HtmlMetaAttributeValuesData.getInstance().f_KEYWORDS, contentValue)
        Dim abstractMetaValidation As MetaValidation = New MetaValidation(HtmlMetaAttributeDataFactory.getInstance().f_NAME, "Abstract", HtmlMetaAttributeValuesData.getInstance().f_ABSTRACT, contentValue)
        Dim descriptionMetaValidation As MetaValidation = New MetaValidation(HtmlMetaAttributeDataFactory.getInstance().f_NAME, "Description", HtmlMetaAttributeValuesData.getInstance().f_DESCRIPTION, contentValue)
        Me.f_metaValidationVector.add(keywordsMetaValidation)
        Me.f_metaValidationVector.add(abstractMetaValidation)
        Me.f_metaValidationVector.add(descriptionMetaValidation)
        End Sub
    

        Public Sub New(ByVal document_ As Document)
            Me.jfields_MetasValidation()
        Throw JR.toThrow(New JException(CommonStrings.getInstance().f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Try
            Dim valid As Object = True
            Return valid
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to validate form", Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Validating Form"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overloads Overrides Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(HtmlMetasData.getInstance().f_NAME)
        Dim metaArray As MetaValidation() = CType(Me.f_metaValidationVector.toArrayType(New MetaValidation((Me.f_metaValidationVector.size()) - 1) {}), MetaValidation())
        Dim size As Integer = metaArray.Length
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim metaValidation_ As MetaValidation = metaArray(i)
            node_.appendChild(metaValidation_.toXmlNode(document_))
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

