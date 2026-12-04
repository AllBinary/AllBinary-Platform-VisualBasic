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

    Public Class CustomUriTransformView
        Implements TransformInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_transformInfoInterface As TransformInfoInterface
        Public f_transformDocumentInterface As TransformDocumentInterface
        Public f_NO_TYPE As Integer

        Private Sub jfields_CustomUriTransformView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
            Me.f_NO_TYPE = 0
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            Me.jfields_CustomUriTransformView()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface_.getName()), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.setTransformInfoInterface(transformInfoInterface_)
        Me.setTransformDocumentInterface(TransformDocumentFactory.getInstance())
        End Sub
    

        Public Overridable Overloads Function getTypeId() As Integer
        Return Me.f_NO_TYPE
        End Function
    

        Public Overridable Overloads Function getTransformInfoInterface() As TransformInfoInterface
        Return Me.f_transformInfoInterface
        End Function
    

        Public Overridable Overloads Sub setTransformInfoInterface(ByVal transformInfoInterface_ As TransformInfoInterface)
        Me.f_transformInfoInterface = transformInfoInterface_
        End Sub
    

        Public Overridable Overloads Function getTransformDocumentInterface() As TransformDocumentInterface
        Return Me.f_transformDocumentInterface
        End Function
    

        Public Overridable Overloads Sub setTransformDocumentInterface(ByVal transformDocumentInterface_ As TransformDocumentInterface)
        Me.f_transformDocumentInterface = transformDocumentInterface_
        End Sub
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Return Me.f_transformDocumentInterface.getDoc()
        End Function
    

        Public Overridable Overloads Function getDoc() As Document
        Dim document_ As Document = Me.getTransformInfoInterface().getDataDocument()
        Dim dataNode As Node = Me.getTransformDocumentInterface().getDoc().importNode(document_.getFirstChild(), True)
        If dataNode IsNot Nothing Then
            Me.getTransformDocumentInterface().getBaseNode().appendChild(dataNode)
        End If
        Return Me.getTransformDocumentInterface().getDoc()
        End Function
    

        Public Overridable Overloads Function view() As String
        Try
            Dim success As String = XmlDocumentHelper.toString(Me.getDoc())
            Dim result As String = New TransformInfoCustomUriTransformer(Me.f_abeClientInformation, Me.getTransformInfoInterface()).translate(success)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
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

