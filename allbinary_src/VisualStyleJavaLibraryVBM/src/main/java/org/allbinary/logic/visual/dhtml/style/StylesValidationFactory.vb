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

    Public Class StylesValidationFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As StylesValidationFactory

        Shared Sub New()
            StylesValidationFactory.f_instance = New StylesValidationFactory()
        End Sub

        Private Sub jfields_StylesValidationFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As StylesValidationFactory
        Return StylesValidationFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_StylesValidationFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal document_ As Document) As BasicArrayList
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim nodeList As NodeList = document_.getElementsByTagName(StylesData.getInstance().f_NAME)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Style Present: " & JR.str(XmlDocumentHelper.toString(document_)), Me, commonStrings_.f_GET_INSTANCE)
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Styles Present: " & JR.str(nodeList.getLength()), Me, commonStrings_.f_GET_INSTANCE)
        End If
        If True Then
        Dim index As Integer = 0
        Do While index < nodeList.getLength()
            Dim stylesNode As Node = nodeList.item(index)
            Dim styleNodeList As BasicArrayList = DomSearchHelper.getAllNodes(StyleData.getInstance().f_NAME, stylesNode.getChildNodes())
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Number Of Style Nodes Present: " & JR.str(styleNodeList.size()), Me, commonStrings_.f_GET_INSTANCE)
            End If
            If True Then
            Dim styleNodesIndex As Integer = 0
            Do While styleNodesIndex < styleNodeList.size()
                Dim styleNode As Node = CType(styleNodeList.[get](styleNodesIndex), Node)
                Dim cssElementStyleNodeList As BasicArrayList = DomSearchHelper.getAllNodes(CssElementData.getInstance().f_NAME, styleNode.getChildNodes())
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Number Of Element Nodes Present: " & JR.str(cssElementStyleNodeList.size()), Me, commonStrings_.f_GET_INSTANCE)
                End If
                Return CssElementsValidationFactory.getInstance(cssElementStyleNodeList)
            jcontinue2:
                styleNodesIndex += 1
            Loop
            End If
            jbreak2:
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("No Style Present", Me, commonStrings_.f_GET_INSTANCE)
        End If
        Return New BasicArrayListD()
        End Function
    

        Public Shared Overloads Function getInstance(ByVal hashMap As HashMap) As BasicArrayList
        Dim stylesDocument As Document = CType(hashMap.[get](NameSpaceRequestParamData.f_DOCUMENT), Document)
        Return StylesValidationFactory.getInstance().getInstance(stylesDocument)
        End Function
    End Class

End Namespace

