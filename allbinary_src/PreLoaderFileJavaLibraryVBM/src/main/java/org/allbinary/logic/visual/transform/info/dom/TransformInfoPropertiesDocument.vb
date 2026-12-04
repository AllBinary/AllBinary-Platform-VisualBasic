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

    Public Class TransformInfoPropertiesDocument
        Public f_logUtil As LogUtil
        Public f_document As Document

        Private Sub jfields_TransformInfoPropertiesDocument()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal filePath As String)
            Me.jfields_TransformInfoPropertiesDocument()
        Dim xmlFile As AbFile = AbFile.createAbFile(filePath)
        Me.f_document = DomDocumentFileHelper.createDocument(xmlFile)
        End Sub
    

        Public Overridable Overloads Function toTransformInfoPropertiesHashMap() As HashMap
        Try
            Dim transformInfoPropertiesHashMap As HashMap = StdUtil.getInstance().createHashMap()
            Dim transformInfosNode As Node = Me.f_document.getElementsByTagName(TransformInfosData.getInstance().f_NAME).item(0)
            Dim transformInfosChildNodeList As NodeList = transformInfosNode.getChildNodes()
            Dim transformInfoNodeVector As BasicArrayList = DomSearchHelper.getAllNodes(TransformInfoData.getInstance().f_NAME, transformInfosChildNodeList)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Size: " & JR.str(transformInfoNodeVector.size()), Me, "toTransformInfoPropertiesHashMap()")
            End If
            Dim size As Integer = transformInfoNodeVector.size()
            Dim node_ As Node = Nothing
            Dim transformInfoProperties_ As TransformInfoProperties = Nothing
            If True Then
            Dim index As Integer = 0
            Do While index < size
                node_ = CType(transformInfoNodeVector.[get](index), Node)
                transformInfoProperties_ = TransformInfoPropertiesFactory.getInstance().getInstance(node_)
                transformInfoPropertiesHashMap.put(transformInfoProperties_.getName(), transformInfoProperties_)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return transformInfoPropertiesHashMap
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "toTransformInfoPropertiesHashMap()", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

