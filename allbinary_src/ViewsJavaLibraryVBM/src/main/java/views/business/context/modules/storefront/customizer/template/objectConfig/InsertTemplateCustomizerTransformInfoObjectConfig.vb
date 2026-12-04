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

    Public Class InsertTemplateCustomizerTransformInfoObjectConfig
        Inherits NoTemplateTransformInfoObjectConfig
        Public f_logUtil As LogUtil

        Private Sub jfields_InsertTemplateCustomizerTransformInfoObjectConfig()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_InsertTemplateCustomizerTransformInfoObjectConfig()
        
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal document_ As Document)
            MyBase.New(transformInfoInterface_, document_)
            Me.jfields_InsertTemplateCustomizerTransformInfoObjectConfig()
        
        Me.setDocument(Me.generate(Me.toXmlDoc()))
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal name As String, ByVal type As String)
            MyBase.New(transformInfoInterface_, name, type)
            Me.jfields_InsertTemplateCustomizerTransformInfoObjectConfig()
        
        Me.setDocument(Me.generate(Me.toXmlDoc()))
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal aParentViewName As String)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Setting: " & JR.str(aParentViewName), Me, "set()")
        End If
        Dim document_ As Document = Me.toXmlDoc()
        Dim parentComponentsNodeList As NodeList = document_.getElementsByTagName(TransformInfosData.getInstance().f_NAME)
        If (parentComponentsNodeList IsNot Nothing) AndAlso (parentComponentsNodeList.getLength() > 0) Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Replacing", Me, "set()")
            End If
            Dim componentNode As Node = parentComponentsNodeList.item(0).getChildNodes().item(0)
            If componentNode IsNot Nothing Then
                document_.removeChild(componentNode)
            End If
            parentComponentsNodeList.item(0).appendChild(New TransformInfoDomNodeView(aParentViewName).toXmlNode(document_))
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Setting", Me, "set()")
            End If
            Dim objectConfigNode As Node = document_.getElementsByTagName(TransformInfoObjectConfigData.getInstance().f_NAME).item(0)
            Dim parentComponentsNode As Node = document_.createElement(TransformInfosData.getInstance().f_NAME)
            objectConfigNode.appendChild(parentComponentsNode)
            Dim transformInfoDomNodeView_ As TransformInfoDomNodeView = New TransformInfoDomNodeView(aParentViewName)
            parentComponentsNode.appendChild(transformInfoDomNodeView_.toXmlNode(document_))
        End If
        End Sub
    End Class

End Namespace

