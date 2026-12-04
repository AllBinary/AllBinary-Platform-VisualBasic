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

    Public Class CustomizersView
        Inherits HttpStoreComponentView
        Implements DomNodeInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_customizersVector As BasicArrayList

        Private Sub jfields_CustomizersView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_CustomizersView()
        
        Me.f_customizersVector = TransformInfoEntityBuilder.getInstance().getNames(Me.getWeblisketSession().getStoreName())
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Try
            Dim node_ As Node = document_.createElement(TransformTemplateCustomizersData.f_NAME)
            Dim unsortedCustomizerViewVector As BasicArrayList = New BasicArrayListD()
            Dim size As Integer = Me.f_customizersVector.size()
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim viewName As String = CType(Me.f_customizersVector.[get](index), String)
                If (((JString.indexOf(viewName, CustomizerTransformInfoData.f_NAME) > 0) AndAlso (JString.indexOf(viewName, GLOBALS2.f_EDIT) > 0)) AndAlso (JString.indexOf(viewName, BodyData.getInstance().f_VIEWNAMEKEY) > 0)) AndAlso (JString.indexOf(viewName, TitleData.getInstance().f_VIEWNAMEKEY) > 0) Then
                    unsortedCustomizerViewVector.add(viewName)
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Dim objectArray As Object() = CType(unsortedCustomizerViewVector.toArray(), Object())
            Arrays.sort(objectArray, New StringComparator())
            If True Then
            Dim index As Integer = 0
            Do While index < objectArray.Length
                Dim viewName As String = CType(objectArray(index), String)
                Dim viewNameNode As Node = ModDomHelper.createNameValueNodes(document_, TransformTemplateCustomizerData.f_NAME, viewName, TransformTemplateCustomizerUtil.getInstance().getPageNameHack(viewName, Me.getWeblisketSession().getStoreName()))
                node_.appendChild(viewNameNode)
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Return node_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_XSLLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_FAILURE, Me, "toXmlNode", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub addDomNodeInterfaces()
        Me.addDomNodeInterface(CType(Me, DomNodeInterface))
        End Sub
    

        Public Overloads Overrides Function view() As String
        Try
            Me.addDomNodeInterfaces()
            Return MyBase.view()
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

