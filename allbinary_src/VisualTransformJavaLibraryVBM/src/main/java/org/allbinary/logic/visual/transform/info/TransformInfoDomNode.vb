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

    Public Class TransformInfoDomNode
        Public f_logUtil As LogUtil
        Public f_transformInfoInterface As TransformInfoInterface
        Public f_mappedName As String

        Private Sub jfields_TransformInfoDomNode()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal node_ As Node)
            Me.jfields_TransformInfoDomNode()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Constructing TransformInfo From TransformInfoDomNode: " & JR.str(node_.getNodeName()), Me, "TransformInfoDomNode(Node node)")
        End If
        Dim transformInfoData_ As TransformInfoData = TransformInfoData.getInstance()
        Dim attributes As NamedNodeMap = node_.getAttributes()
        Dim attrNode As Attr = CType(attributes.getNamedItem(transformInfoData_.f_NAME), Attr)
        Dim name As String = attrNode.getValue()
        Dim nodeList As NodeList = node_.getChildNodes()
        If nodeList.getLength() > 1 Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Constructing Complete TransformInfo Node For: ")
                stringBuffer.append(name)
                stringBuffer.append(" with ")
                stringBuffer.appendint(CInt(nodeList.getLength()))
                stringBuffer.append(" children")
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "TransformInfoObjectConfigComponent(Node node)")
            End If
            Dim objectFileNameNode As Node = DomSearchHelper.getNode(transformInfoData_.f_OBJECTFILENAME, nodeList)
            Dim objectFileName As String = DomNodeHelper.getTextNodeValue(objectFileNameNode)
            Dim objectConfigFileNameNode As Node = DomSearchHelper.getNode(transformInfoData_.f_OBJECTCONFIGFILENAME, nodeList)
            Dim objectConfigFileName As String = DomNodeHelper.getTextNodeValue(objectConfigFileNameNode)
            Dim templateFileNameNode As Node = DomSearchHelper.getNode(transformInfoData_.f_TEMPLATEFILENAME, nodeList)
            Dim templateFileName As String = DomNodeHelper.getTextNodeValue(templateFileNameNode)
            Dim dataFileNameNode As Node = DomSearchHelper.getNode(transformInfoData_.f_DATAFILENAME, nodeList)
            Dim dataFileName As String = DomNodeHelper.getTextNodeValue(dataFileNameNode)
            Me.f_transformInfoInterface = CType(New TransformInfo(name, objectFileName, objectConfigFileName, templateFileName, dataFileName), TransformInfoInterface)
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Constructing Partial TransformInfo Node For: ")
                stringBuffer.append(name)
                stringBuffer.append(" with ")
                stringBuffer.appendint(CInt(nodeList.getLength()))
                stringBuffer.append(" children")
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "TransformInfoObjectConfigComponent(Node node)")
            End If
            Me.f_transformInfoInterface = CType(New TransformInfo(name), TransformInfoInterface)
        End If
        Dim templateAttrNode As Attr = CType(attributes.getNamedItem(transformInfoData_.f_MAPPED), Attr)
        If templateAttrNode IsNot Nothing Then
            Me.f_mappedName = templateAttrNode.getValue()
        Else
            Me.f_mappedName = Me.getTransformInfoInterface().getName()
        End If
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            Me.jfields_TransformInfoDomNode()
        Me.f_transformInfoInterface = transformInfoInterface_
        Me.f_mappedName = transformInfoInterface_.getName()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal mappedName As String)
            Me.jfields_TransformInfoDomNode()
        Me.f_transformInfoInterface = transformInfoInterface_
        Me.f_mappedName = mappedName
        End Sub
    

        Public Sub New(ByVal name As String, ByVal mappedName As String)
            Me.jfields_TransformInfoDomNode()
        Me.f_transformInfoInterface = New TransformInfo(name)
        Me.f_mappedName = mappedName
        End Sub
    

        Public Overridable Overloads Function getTransformInfoInterface() As TransformInfoInterface
        Return Me.f_transformInfoInterface
        End Function
    

        Public Overridable Overloads Function getMappedName() As String
        Return Me.f_mappedName
        End Function
    

        Public Overridable Overloads Function getReplaceKey() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(("<transform:component name=" & """" & ""))
        stringBuffer.append("body")
        stringBuffer.append(("" & """" & "/>"))
        Dim key As String = JR.toString(stringBuffer)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Component Key: " & JR.str(key), Me, "getReplaceKey()")
        End If
        Return key
        End Function
    End Class

End Namespace

