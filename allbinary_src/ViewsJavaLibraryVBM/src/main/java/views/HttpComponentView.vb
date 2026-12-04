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

    Public Class HttpComponentView
        Inherits TransformInfoHttpComposite
        Implements TransformInterface
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_domNodeInterfaceVector As BasicArrayList
        Public f_transformDocumentInterface As TransformDocumentInterface
        Public f_NO_TYPE As Integer

        Private Sub jfields_HttpComponentView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
            Me.f_NO_TYPE = 0
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_HttpComponentView()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface_.getName()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.f_domNodeInterfaceVector = New BasicArrayListD()
        Me.setTransformDocumentInterface(TransformHttpRequestDocumentFactory.getInstance(Me.getPageContext(), Me.getWeblisketSession()))
        End Sub
    

        Public Overridable Overloads Function getTypeId() As Integer
        Return Me.f_NO_TYPE
        End Function
    

        Public Overridable Overloads Function getTransformDocumentInterface() As TransformDocumentInterface
        Return Me.f_transformDocumentInterface
        End Function
    

        Public Overridable Overloads Sub setTransformDocumentInterface(ByVal transformDocumentInterface_ As TransformDocumentInterface)
        Me.f_transformDocumentInterface = transformDocumentInterface_
        End Sub
    

        Public Overridable Overloads Sub addDomNodeInterface(ByVal domNodeInterface_ As DomNodeInterface)
        Me.f_domNodeInterfaceVector.add(domNodeInterface_)
        End Sub
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Try
            Dim size As Integer = Me.f_domNodeInterfaceVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim domNodeInterface_ As DomNodeInterface = CType(Me.f_domNodeInterfaceVector.[get](index), DomNodeInterface)
                Me.f_transformDocumentInterface.getBaseNode().appendChild(domNodeInterface_.toXmlNode(Me.f_transformDocumentInterface.getDoc()))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return Me.getTransformDocumentInterface().getDoc()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "toXmlDoc()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getDoc() As Document
        Dim document_ As Document = Me.getTransformInfoInterface().getDataDocument()
        Dim node_ As Node = DomNodeHelper.getFirstChildElement(document_)
        If node_ IsNot Nothing Then
            Dim dataNode As Node = Me.getTransformDocumentInterface().getDoc().importNode(node_, True)
            If dataNode IsNot Nothing Then
                Me.getTransformDocumentInterface().getBaseNode().appendChild(dataNode)
            End If
        End If
        Return Me.getTransformDocumentInterface().getDoc()
        End Function
    

        Public Overridable Overloads Function view() As String
        Try
            Me.toXmlDoc()
            Dim success As String = XmlDocumentHelper.toString(Me.getDoc())
            Dim result As String = New BasicTransformer(Me.f_abeClientInformation, Me.getTransformInfoInterface()).translate(success)
            Return result
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function getTransformInfoInterface() As TransformInfoInterface
        Return MyBase.getTransformInfoInterface()
        End Function

        Private Function jimpl_TransformInterface_getTypeId_1() As Integer Implements TransformInterface.getTypeId
            Return Me.getTypeId()
        End Function

        Private Sub jimpl_TransformInterface_setTransformDocumentInterface_2(ByVal jp0 As TransformDocumentInterface) Implements TransformInterface.setTransformDocumentInterface
            Me.setTransformDocumentInterface(jp0)
        End Sub

        Private Function jimpl_TransformInterface_getTransformDocumentInterface_3() As TransformDocumentInterface Implements TransformInterface.getTransformDocumentInterface
            Return Me.getTransformDocumentInterface()
        End Function

        Private Function jimpl_TransformInterface_view_4() As String Implements TransformInterface.view
            Return Me.view()
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function

        Private Function jimpl_CompositeTransformInfoInterface_getTransformInfoInterface_1() As TransformInfoInterface Implements CompositeTransformInfoInterface.getTransformInfoInterface
            Return Me.getTransformInfoInterface()
        End Function
    End Class

End Namespace

