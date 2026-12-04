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

    Public Class NoTemplateTransformInfoObjectConfig
        Inherits TransformInfoObjectConfig
        Public f_logUtil As LogUtil

        Private Sub jfields_NoTemplateTransformInfoObjectConfig()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_NoTemplateTransformInfoObjectConfig()
        
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal document_ As Document)
            MyBase.New(transformInfoInterface_, document_)
            Me.jfields_NoTemplateTransformInfoObjectConfig()
        
        Me.setDocument(Me.generate(Me.toXmlDoc()))
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal name As String, ByVal type As String)
            MyBase.New(transformInfoInterface_, name, type)
            Me.jfields_NoTemplateTransformInfoObjectConfig()
        
        Me.setDocument(Me.generate(Me.toXmlDoc()))
        End Sub
    

        Public Overridable Overloads Function generate(ByVal objectConfigDocument As Document) As Document
        Dim docString As String = XmlDocumentHelper.toString(objectConfigDocument)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Initial ObjectConfig: " & JR.str(docString), Me, "generate()")
        End If
        Dim storeName As String = Me.getTransformInfoInterface().getStoreName()
        Dim viewName As String = Me.getTransformInfoInterface().getName()
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim VARKEY As String = TransformInfoObjectConfigData.getInstance().f_VARKEY
        hashMap.put(JR.str(VARKEY) & JR.str(StoreFrontData.getInstance().f_NAME), storeName)
        hashMap.put(JR.str(VARKEY) & JR.str(TransformInfoData.getInstance().f_OWNER), viewName)
        Dim pageName As String = TransformTemplateCustomizerUtil.getInstance().getPageNameHack(Me.getTransformInfoInterface().getName(), Me.getTransformInfoInterface().getStoreName())
        hashMap.put(JR.str(VARKEY) & JR.str(TransformInfoData.getInstance().f_PARTIAL), pageName)
        Dim replace_ As Replace = New Replace(hashMap)
        Dim newObjectConfigDocument As Document = DomDocumentHelper.create(replace_.all(docString))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Final ObjectConfig: " & JR.str(XmlDocumentHelper.toString(newObjectConfigDocument)), Me, "generate()")
        End If
        Return newObjectConfigDocument
        End Function
    End Class

End Namespace

