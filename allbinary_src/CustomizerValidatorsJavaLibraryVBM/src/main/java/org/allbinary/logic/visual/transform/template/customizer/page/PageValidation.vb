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

    Public Class PageValidation
        Inherits Validation
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_title As TitleValidation

        Private Sub jfields_PageValidation()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_PageValidation()
        Me.f_title = New TitleValidation()
        End Sub
    

        Public Sub New(ByVal document_ As Document)
            Me.jfields_PageValidation()
        Dim node_ As Node = DomSearchHelper.getNode(TitleData.getInstance().f_NAME, document_.getElementsByTagName(PageData.getInstance().f_NAME))
        Me.f_title = New TitleValidation(node_)
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_PageValidation()
        Me.getFormData(hashMap)
        End Sub
    

        Public Overridable Overloads Sub getFormData(ByVal hashMap As HashMap)
        Me.f_title = New TitleValidation(hashMap)
        End Sub
    

        Public Overloads Overrides Function isValid() As Object
        Try
            Dim valid As Object = True
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("PageValidation", Me, Me.f_commonStrings.f_IS_VALID)
            End If
            If Not (Me.f_title.isValid().booleanValue()) Then
                valid = False
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("PageValidation: " & JR.str(valid), Me, Me.f_commonStrings.f_IS_VALID)
            End If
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
            If Not (Me.f_title.isValid().booleanValue()) Then
                stringBuffer.append(Me.f_title.validationInfo())
            End If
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
        Dim node_ As Node = document_.createElement(PageData.getInstance().f_NAME)
        node_.appendChild(Me.f_title.toXmlNode(document_))
        Return node_
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

