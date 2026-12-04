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

    Public Class WorkAreaDom
        Public f_name_u0 As String
        Public f_canvasNodeList As BasicArrayList
        Public Const f_WORKAREA As String = "workArea"
        Public Const f_NAME_u4 As String = "name"
        Public Const f_FRAMES As String = "frames"
    

        Public Sub New(ByVal document_ As Document)
        Dim workAreaNodeList As NodeList = document_.getElementsByTagName(WorkAreaDom.f_WORKAREA)
        If workAreaNodeList IsNot Nothing Then
            Dim numberOfworkAreas As Integer = workAreaNodeList.getLength()
            If numberOfworkAreas = 1 Then
                Dim numberOfNodes As Integer = workAreaNodeList.getLength()
                Dim nameNode As Node = DomHelper.getInstance().searchNodeList(WorkAreaDom.f_NAME_u4, workAreaNodeList.item(0).getChildNodes())
                Dim nameTextNode As Node = nameNode.getFirstChild()
                Me.f_name_u0 = nameTextNode.getNodeValue()
            Else
                Throw JR.toThrow(New JException("Wrong Number of WorkAreas: " & JR.str(numberOfworkAreas)))
            End If
            Me.f_canvasNodeList = DomHelper.getInstance().getChildrenWithoutTextNodes(WorkAreaDom.f_FRAMES, workAreaNodeList.item(0).getChildNodes())
        Else
            Throw JR.toThrow(New JException("workArea Node Not Found"))
        End If
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name_u0
        End Function
    

        Public Overridable Overloads Function getCanvasNodes() As BasicArrayList
        Return Me.f_canvasNodeList
        End Function
    End Class

End Namespace

