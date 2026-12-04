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

    Public Class CompoundContextTransformInfoObjectConfig
        Inherits GenericStoreTransformInfoObjectConfig
        Public f_logUtil As LogUtil

        Private Sub jfields_CompoundContextTransformInfoObjectConfig()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(abeClientInformation, transformInfoInterface_)
            Me.jfields_CompoundContextTransformInfoObjectConfig()
        
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal document_ As Document)
            MyBase.New(abeClientInformation, transformInfoInterface_, document_)
            Me.jfields_CompoundContextTransformInfoObjectConfig()
        
        Me.setDocument(Me.generate(Me.toXmlDoc()))
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal name As String, ByVal type As String)
            MyBase.New(abeClientInformation, transformInfoInterface_, name, type)
            Me.jfields_CompoundContextTransformInfoObjectConfig()
        
        Me.setDocument(Me.generate(Me.toXmlDoc()))
        End Sub
    

        Public Overridable Overloads Function [get]() As String
        Dim storeName As String = Me.getTransformInfoInterface().getStoreName()
        Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(Me.getTransformInfoInterface(), TransformInfoHttpInterface)
        Dim templateNameOverride As String = StringUtil.getInstance().getNonNull(CType(httpTransformInfoInterface.getPropertiesHashMap().[get](TransformInfoData.getInstance().f_PARTIAL), String))
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(storeName)
        stringBuffer.append(templateNameOverride)
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(RootTransformInfoData.f_NAME)
        Dim rootComponentInterface As TransformInterface = TransformFactory.getInstance().getInstance(Me.f_abeClientInformation, JR.toString(stringBuffer), Me.getTransformInfoInterface())
        Dim viewVector As BasicArrayList = Me.getTransformDomNodes()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Root View Called with: " & JR.str(viewVector.size()), Me, "get(transformInfoInterface)")
        End If
        Dim rootView As String = rootComponentInterface.view()
        Dim startXMLHeader As String = ("<xsl:text disable-output-escaping=" & """" & "yes" & """" & " ><![CDATA[")
        Dim endXMLHeader As String = "]]></xsl:text>"
        Dim size As Integer = viewVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim objectConfigTransformInfoDomNode As TransformInfoDomNode = CType(viewVector.[get](index), TransformInfoDomNode)
            Dim templateKey As String = objectConfigTransformInfoDomNode.getReplaceKey()
            Dim componentInterface As TransformInterface = TransformFactory.getInstance().getInstance(Me.f_abeClientInformation, objectConfigTransformInfoDomNode.getTransformInfoInterface().getName(), Me.getTransformInfoInterface())
            Dim replacementViewString As String = componentInterface.view()
            replacementViewString = DocumentToNode.convertDocumentToNodeString(replacementViewString)
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append(startXMLHeader)
            stringBuffer.append(replacementViewString)
            stringBuffer.append(endXMLHeader)
            Dim templateValue As String = JR.toString(stringBuffer)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append("Replacing: ")
                stringBuffer.append(templateKey)
                stringBuffer.append(" with ")
                stringBuffer.append(templateValue)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "get()")
            End If
            Dim replace_ As Replace = New Replace(templateKey, templateValue)
            rootView = replace_.all(rootView)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("End: Result of a compound view: " & JR.str(rootView), Me, "get()")
        End If
        Return rootView
        End Function
    

        Public Overridable Overloads Function createInputStream() As InputStream
        Dim completeTemplateViewBytes As SByte() = JString.getBytes(Me.[get]())
        Dim bais As ByteArrayInputStream = New ByteArrayInputStream(completeTemplateViewBytes)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Template: " & JR.str(JString.toString(JString.newString(completeTemplateViewBytes))), Me, "createInputStream()")
        End If
        Return bais
        End Function
    End Class

End Namespace

