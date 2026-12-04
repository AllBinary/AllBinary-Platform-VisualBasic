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

    Public Class CssStyleValidation
        Inherits Validation
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_cssStyleElementVector As BasicArrayList

        Private Sub jfields_CssStyleValidation()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_CssStyleValidation()
        Me.f_cssStyleElementVector = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal document_ As Document)
            Me.jfields_CssStyleValidation()
        Me.f_cssStyleElementVector = StylesValidationFactory.getInstance().getInstance(document_)
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_CssStyleValidation()
        Me.f_cssStyleElementVector = StylesValidationFactory.getInstance(hashMap)
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Try
            Dim isValid_ As Object = True
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Dim size As Integer = Me.f_cssStyleElementVector.size()
            If True Then
            Dim i As Integer = 0
            Do While i < size
                Dim styleValidationInterface As ValidationInterface = CType(Me.f_cssStyleElementVector.[get](i), ValidationInterface)
                If Not (styleValidationInterface.isValid().booleanValue()) Then
                    isValid_ = False
                End If
            jcontinue1:
                i += 1
            Loop
            End If
            jbreak1:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("End: " & JR.str(isValid_), Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Return isValid_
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
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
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
        Dim node_ As Node = document_.createElement(StylesData.getInstance().f_NAME)
        Dim styleNode As Node = document_.createElement(StyleData.getInstance().f_NAME)
        node_.appendChild(styleNode)
        Dim size As Integer = Me.f_cssStyleElementVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            Dim styleDomNodeInterface As DomNodeInterface = CType(Me.f_cssStyleElementVector.[get](i), DomNodeInterface)
            styleNode.appendChild(styleDomNodeInterface.toXmlNode(document_))
        jcontinue2:
            i += 1
        Loop
        End If
        jbreak2:
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

