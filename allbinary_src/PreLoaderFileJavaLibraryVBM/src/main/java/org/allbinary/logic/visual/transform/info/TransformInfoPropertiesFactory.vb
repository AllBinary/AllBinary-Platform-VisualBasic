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

    Public Class TransformInfoPropertiesFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As TransformInfoPropertiesFactory

        Shared Sub New()
            TransformInfoPropertiesFactory.f_instance = New TransformInfoPropertiesFactory()
        End Sub

        Private Sub jfields_TransformInfoPropertiesFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfoPropertiesFactory
        Return TransformInfoPropertiesFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformInfoPropertiesFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal node_ As Node) As TransformInfoProperties
        Dim transformInfoChildNodeList As NodeList = node_.getChildNodes()
        Dim transformInfoData_ As TransformInfoData = TransformInfoData.getInstance()
        Dim attributes As NamedNodeMap = node_.getAttributes()
        Dim attrNode As Attr = CType(attributes.getNamedItem(transformInfoData_.f_NAME), Attr)
        Dim name As String = attrNode.getValue()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF(JR.str(CommonLabels.getInstance().f_NEXT) & " View Name: " & JR.str(name), Me, "toTransformInfoPropertiesHashMap()")
        End If
        Dim labelNode As Node = DomSearchHelper.getNodeNoThrow(transformInfoData_.f_LABEL, transformInfoChildNodeList)
        Dim label As String = DomNodeHelper.getTextNodesValue(labelNode)
        If label Is Nothing Then
            label = name
        End If
        Dim descriptionNode As Node = DomSearchHelper.getNode(transformInfoData_.f_DESCRIPTION, transformInfoChildNodeList)
        Dim description As String = DomNodeHelper.getTextNodesValue(descriptionNode)
        Dim objectFileNode As Node = DomSearchHelper.getNode(transformInfoData_.f_OBJECTFILENAME, transformInfoChildNodeList)
        Dim objectFileName As String = DomNodeHelper.getTextNodeValue(objectFileNode)
        Dim objectConfigFileNode As Node = DomSearchHelper.getNode(transformInfoData_.f_OBJECTCONFIGFILENAME, transformInfoChildNodeList)
        Dim objectConfigFileName As String = DomNodeHelper.getTextNodeValue(objectConfigFileNode)
        Dim templateFileNode As Node = DomSearchHelper.getNode(transformInfoData_.f_TEMPLATEFILENAME, transformInfoChildNodeList)
        Dim templateFileName As String = DomNodeHelper.getTextNodeValue(templateFileNode)
        Dim transformInfoProperties_ As TransformInfoProperties = New TransformInfoProperties(name, label, description, objectFileName, objectConfigFileName, templateFileName)
        Return transformInfoProperties_
        End Function
    End Class

End Namespace

