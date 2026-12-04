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

    Public Class GenericStoreTransformInfoObjectConfig
        Inherits TransformInfoObjectConfig
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface

        Private Sub jfields_GenericStoreTransformInfoObjectConfig()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_GenericStoreTransformInfoObjectConfig()
        
        Me.f_abeClientInformation = abeClientInformation
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal document_ As Document)
            MyBase.New(transformInfoInterface_, document_)
            Me.jfields_GenericStoreTransformInfoObjectConfig()
        
        Me.f_abeClientInformation = abeClientInformation
        Me.setDocument(Me.generate(Me.toXmlDoc()))
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal name As String, ByVal type As String)
            MyBase.New(transformInfoInterface_, name, type)
            Me.jfields_GenericStoreTransformInfoObjectConfig()
        
        Me.f_abeClientInformation = abeClientInformation
        Me.setDocument(Me.generate(Me.toXmlDoc()))
        End Sub
    

        Public Overridable Overloads Function generate(ByVal objectConfigDocument As Document) As Document
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("TransformInfo: ")
            If Me.getTransformInfoInterface() IsNot Nothing Then
                stringBuffer.append(Me.getTransformInfoInterface().getName())
            Else
                stringBuffer.append("No Owner!?#@")
            End If
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "generate()")
        End If
        Dim transformInfoHttpStoreInterface As TransformInfoHttp = CType(Me.getTransformInfoInterface(), TransformInfoHttp)
        Dim objectConfigDocumentString As String = XmlDocumentHelper.toString(objectConfigDocument)
        Dim replaceHashMap As HashMap = Me.createReplaceHashMap(transformInfoHttpStoreInterface, objectConfigDocumentString)
        Return Me.generate(objectConfigDocumentString, replaceHashMap)
        End Function
    

        Public Overloads Function createReplaceHashMap(ByVal transformInfoHttpStoreInterface As TransformInfoHttp, ByVal objectConfigDocumentString As String) As HashMap
        Dim storeName As String = transformInfoHttpStoreInterface.getStoreName()
        Dim hashMap As HashMap = Me.createHashMap(transformInfoHttpStoreInterface, objectConfigDocumentString)
        Dim transformInfoObjectConfigData_ As TransformInfoObjectConfigData = TransformInfoObjectConfigData.getInstance()
        hashMap.put(JR.str(transformInfoObjectConfigData_.f_VARKEY) & JR.str(StoreFrontData.getInstance().f_NAME), storeName)
        Dim pageName As String = TransformTemplateCustomizerUtil.getInstance().getPageNameHack(Me.getTransformInfoInterface().getName(), storeName)
        hashMap.put(JR.str(transformInfoObjectConfigData_.f_VARKEY) & JR.str(TransformInfoData.getInstance().f_PARTIAL), pageName)
        Return hashMap
        End Function
    

        Public Overloads Function createHashMap(ByVal transformInfoHttpStoreInterface As TransformInfoHttp, ByVal objectConfigDocumentString As String) As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim storeName As String = transformInfoHttpStoreInterface.getStoreName()
        Dim propertiesHashMap As HashMap = transformInfoHttpStoreInterface.getPropertiesHashMap()
        Dim templateNameOverride As String = StringUtil.getInstance().getNonNull(CType(propertiesHashMap.[get](TransformInfoData.getInstance().f_PARTIAL), String))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("TemplateNameOverride: " & JR.str(templateNameOverride), Me, "generate()")
        End If
        Dim templateNameStringBuffer As StringMaker = New StringMaker()
        templateNameStringBuffer.append(storeName)
        templateNameStringBuffer.append(templateNameOverride)
        templateNameStringBuffer.append(CommonSeps.getInstance().f_SPACE)
        templateNameStringBuffer.append(RootTransformInfoData.f_NAME)
        Dim templateNameKey As String = JR.str(TransformInfoObjectConfigData.getInstance().f_VARKEY) & JR.str(TransformInfoData.getInstance().f_OWNER)
        If JString.indexOf(objectConfigDocumentString, templateNameKey) <> (-1) Then
            Dim templateInterface As TransformTemplateInterface = TransformTemplateFactory.getInstance().getInstance(Me.f_abeClientInformation, JR.toString(templateNameStringBuffer), transformInfoHttpStoreInterface.getPropertiesHashMap(), transformInfoHttpStoreInterface.getPageContext())
            Dim selectedTemplate As String = templateInterface.getName()
            hashMap.put(templateNameKey, selectedTemplate)
        End If
        Return hashMap
        End Function
    

        Public Overloads Function generate(ByVal objectConfigDocumentString As String, ByVal hashMap As HashMap) As Document
        Dim replace_ As Replace = New Replace(hashMap)
        Dim newObjectConfigDocument As Document = DomDocumentHelper.create(replace_.all(objectConfigDocumentString))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Final ObjectConfig: " & JR.str(XmlDocumentHelper.toString(newObjectConfigDocument)), Me, "generate()")
        End If
        Return newObjectConfigDocument
        End Function
    End Class

End Namespace

