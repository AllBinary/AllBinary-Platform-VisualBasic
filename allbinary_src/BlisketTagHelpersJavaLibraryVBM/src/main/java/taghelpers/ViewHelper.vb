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

    Public Class ViewHelper
        Implements TransformInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_componentInterface As TransformInterface
        Public f_NO_TYPE As Integer

        Private Sub jfields_ViewHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
            Me.f_NO_TYPE = 0
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_ViewHelper()
        Me.f_componentInterface = TransformFactory.getInstance().getInstance(Me.f_abeClientInformation, hashMap, pageContext)
        End Sub
    

        Public Overridable Overloads Function getTypeId() As Integer
        Return Me.f_NO_TYPE
        End Function
    

        Public Overridable Overloads Function view() As String
        Try
            Return Me.f_componentInterface.view()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to View: "
            If Me.f_componentInterface IsNot Nothing Then
            [error] = JR.str([error]) & JR.str(JR.getClass(Me.f_componentInterface))
            Else
            [error] = JR.str([error]) & "Unknown"
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Try
            Throw JR.toThrow(New JException("Hmm: " & JR.str(Me.f_componentInterface.getTransformDocumentInterface().getDoc())))
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to View: "
            If Me.f_componentInterface IsNot Nothing Then
            [error] = JR.str([error]) & JR.str(JR.getClass(Me.f_componentInterface))
            Else
            [error] = JR.str([error]) & "Unknown"
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getViewObject() As TransformInterface
        Return Me.f_componentInterface
        End Function
    

        Public Overridable Overloads Function getTransformInfoInterface() As TransformInfoInterface
        Return Me.f_componentInterface.getTransformInfoInterface()
        End Function
    

        Public Overridable Overloads Function getTransformDocumentInterface() As TransformDocumentInterface
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub setTransformDocumentInterface(ByVal viewDocumentInterface As TransformDocumentInterface)
        Return
        End Sub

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

