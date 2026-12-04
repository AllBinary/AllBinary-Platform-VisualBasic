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

    Public Class GraphicItemFactory
        Public f_graphicItems As HashMap
        Public f_DEFAULT As GraphicsItemInterfaceFactoryInterface
        Public Shared f_instance As GraphicItemFactory

        Shared Sub New()
            GraphicItemFactory.f_instance = New GraphicItemFactory()
        End Sub

        Private Sub jfields_GraphicItemFactory()
            Me.f_DEFAULT = New SelectionToolFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As GraphicItemFactory
        Return GraphicItemFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_GraphicItemFactory()
        Me.f_graphicItems = StdUtil.getInstance().createHashMap()
        Me.f_graphicItems.put(LinesGraphicItem.getStaticName(), New LinesGraphicItemFactory())
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal itemName As String) As GraphicsItemInterfaceFactoryInterface
        Dim graphicsItemInterfaceFactoryInterface_ As GraphicsItemInterfaceFactoryInterface = CType(Me.f_graphicItems.[get](itemName), GraphicsItemInterfaceFactoryInterface)
        If graphicsItemInterfaceFactoryInterface_ Is Nothing Then
            graphicsItemInterfaceFactoryInterface_ = Me.f_DEFAULT
        End If
        Return graphicsItemInterfaceFactoryInterface_
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal graphicItemNodeList As BasicArrayList) As HashMap
        Dim numberOfItems As Integer = graphicItemNodeList.size()
        Dim graphicItemHashMap As HashMap = StdUtil.getInstance().createHashMap()
        If LOGGING.contains(LOGGING.f_MENUEVENT) Then
        End If
        If True Then
        Dim index As Integer = 0
        Do While index < numberOfItems
            Dim graphicItem As GraphicItemInterface = GraphicItemBuilder.getInstance(CType(graphicItemNodeList.[get](index), Node))
            graphicItemHashMap.put(graphicItem.getTreeNode(), graphicItem)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return graphicItemHashMap
        End Function
    End Class

End Namespace

